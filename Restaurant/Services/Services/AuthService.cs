using Hangfire;
using Microsoft.AspNetCore.RateLimiting;

namespace ECommerce.Services.Services;

public class AuthService(UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    IRoleRepo roleRepo,
    IJwtProvider jwtProvider,
    IEmailSender emailSender,
    ILogger<AuthService> logger,
    IHttpContextAccessor httpContextAccessor
    ) : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly SignInManager<ApplicationUser> _signInManager = signInManager;
    private readonly IRoleRepo _roleRepo = roleRepo;
    private readonly IJwtProvider _jwtProvider = jwtProvider;
    private readonly IEmailSender _emailSender = emailSender;
    private readonly ILogger<AuthService> _logger = logger;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly int _RefreshTokenExpiryDays = 14;

    public async Task<Result> ResetPasswordAsync(ResetPasswordRequest request)
    {

        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null || !user.EmailConfirmed) return Result.Failure(UserErrors.InvalidCode);

        IdentityResult result;

        try
        {
            var code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(request.Code));
            result = await _userManager.ResetPasswordAsync(user, code, request.NewPassword);

        }
        catch (FormatException ex)
        {
            result = IdentityResult.Failed(_userManager.ErrorDescriber.InvalidToken());
        }

        if (result.Succeeded) return Result.Success();

        var error = result.Errors.First();
        return Result.Failure(new Error(error.Code, error.Description, StatusCodes.Status401Unauthorized));
    }

    public async Task<Result> SendResetPasswordEmailAsync(string Email)
    {
        var user = await _userManager.FindByEmailAsync(Email);
        if (user is null) return Result.Success();

        if (user.EmailConfirmed is false)
            return Result.Failure(UserErrors.EmailNoteConfirmed with { statusCode = StatusCodes.Status400BadRequest });

        var code = await _userManager.GeneratePasswordResetTokenAsync(user);
        code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

        var origin = _httpContextAccessor.HttpContext!.Request.Headers.Origin;

        var body = EmailBodyBuilder.GenerateEmailBody("ForgetPassword", new Dictionary<string, string>
        {
            { "{{name}}", user.Name },
            { "{{action_url}}", $"{origin}/auth/forgetPassword?Email={user.Id}&code={code}" }
        });

        BackgroundJob.Enqueue(() => _emailSender.SendEmailAsync(user.Email!, "E-Commerce: Change Password", body));

        return Result.Success();
    }

    public async Task<Result> ResendConfirmationEmailAsync(ResendConfirmationEmailRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null) return Result.Success();

        if (user.EmailConfirmed) return Result.Failure(UserErrors.DuplicatedConfirmation);

        var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

        _logger.LogInformation("Resend Confirmation Code: {code}", code);

        await SendConfirmationEmail(user, code);
        
        return Result.Success();
    }

    public async Task<Result<AuthResponse>> GetRefreshTokenAsync(string token, string refreshToken, CancellationToken cancellationToken)
    {
        var userId = _jwtProvider.ValidationToken(token);
        if (userId.IsSuccess) return Result.Failure<AuthResponse>(AuthErrors.NotValidToken);

        var user = await _userManager.FindByIdAsync(userId.Value);
        if (user is null) return Result.Failure<AuthResponse>(AuthErrors.NotValidToken);

        if (user.IsDisable)
            return Result.Failure<AuthResponse>(UserErrors.DisableUser);

        if (user.LockoutEnd > DateTime.UtcNow)
            return Result.Failure<AuthResponse>(UserErrors.LockedUser);

        var userRefreshToken = user.RefreshTokens.SingleOrDefault(x => x.Token == refreshToken && x.IsActive);
        if (userRefreshToken is null) return Result.Failure<AuthResponse>(AuthErrors.NotValidToken);

        userRefreshToken.RevokedOn = DateTime.UtcNow;

        var roles = await _userManager.GetRolesAsync(user);

        var permissions = await _roleRepo.GetPermissionsAsync(roles, cancellationToken);

        var (NewToken, ExpiresIn) = _jwtProvider.GenerateToken(user, roles, permissions!);

        var NewRefreshToken = GenerateRefreshToken();
        var RefreshTokenExpiration = DateTime.UtcNow.AddDays(_RefreshTokenExpiryDays);

        user.RefreshTokens.Add(new RefreshToken
        {
            Token = NewRefreshToken,
            ExpiresOn = RefreshTokenExpiration,
        });

        await _userManager.UpdateAsync(user);

        var response = new AuthResponse(userId.Value, user.Email!, user.Name,
            NewToken, ExpiresIn, NewRefreshToken, RefreshTokenExpiration);

        return Result.Success(response);
    }

    public async Task<Result<AuthResponse>> LoginAsync(string Email, string Password, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(Email);
        if (user == null) return Result.Failure<AuthResponse>(UserErrors.credentialError);

        if (user.IsDisable) return Result.Failure<AuthResponse>(UserErrors.DisableUser);

        var result = await _signInManager.PasswordSignInAsync(user, Password, false, true);
        if (result.Succeeded)
        {
            var roles = await _userManager.GetRolesAsync(user);

            var permissions = await _roleRepo.GetPermissionsAsync(roles, cancellationToken);

            var (token, ExpiryIn) = _jwtProvider.GenerateToken(user, roles, permissions!);
            var RefreshToken = GenerateRefreshToken();
            var refreshTokenExpiration = DateTime.UtcNow.AddDays(_RefreshTokenExpiryDays);

            user.RefreshTokens.Add(new RefreshToken
            {
                Token = token,
                ExpiresOn = refreshTokenExpiration,
            });
            await _userManager.UpdateAsync(user);
            var response = new AuthResponse(user.Id, user.Name, user.Email!, token, ExpiryIn, RefreshToken, refreshTokenExpiration);
            return Result.Success(response);
        }
        var error = result.IsNotAllowed
            ? UserErrors.EmailNoteConfirmed
            : result.IsLockedOut
            ? UserErrors.LockedUser
            : UserErrors.credentialError;
        return Result.Failure<AuthResponse>(error);
    }
    public async Task<Result> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var emailIsExist = await _userManager.Users.AnyAsync(x => x.Email == request.Email, cancellationToken);
        if (emailIsExist) return Result.Failure(UserErrors.credentialError);

        var user = request.Adapt<ApplicationUser>();

        var result = await _userManager.CreateAsync(user, request.Password);

        if (result.Succeeded)
        {
            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

            _logger.LogInformation("Confirmation Code: {code}", code);

            await SendConfirmationEmail(user, code);

            return Result.Success();
        }

        var error = result.Errors.First();
        return Result.Failure(new Error(error.Code, error.Description, StatusCodes.Status400BadRequest));
    }

    public async Task<Result> ConfirmEmailAsync(ConfirmEmailRequest request)
    {
        var user = await _userManager.FindByIdAsync(request.UserId);
        if (user == null) return Result.Failure(UserErrors.InvalidCode);

        if (user.EmailConfirmed) return Result.Failure(UserErrors.DuplicatedConfirmation);

        var code = request.Code;

        try
        {
            code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
        }
        catch (Exception)
        {
            return Result.Failure(UserErrors.InvalidCode);
        }

        var result = await _userManager.ConfirmEmailAsync(user, code);
        if (result.Succeeded)
        {
            user.Cart = new Cart();
            await _userManager.UpdateAsync(user);
            await _userManager.AddToRoleAsync(user, DefaultRoles.Member);
            return Result.Success();
        }

        var error = result.Errors.First();
        return Result.Failure(new Error(error.Code, error.Description, StatusCodes.Status400BadRequest));
    }

    private async Task SendConfirmationEmail(ApplicationUser user , string code)
    {
        var origin = _httpContextAccessor.HttpContext!.Request.Headers.Origin;

        var emailBody = EmailBodyBuilder.GenerateEmailBody("EmailConfirmation",
                templateModel: new Dictionary<string, string>
                {
                { "{{name}}", user.Name },
                    { "{{action_url}}", $"{origin}/auth/emailConfirmation?UserId={user.Id}&Code={code}" }
                }
            );

        BackgroundJob.Enqueue(() => _emailSender.SendEmailAsync(user.Email!, "✅ ECommerce: Email Confirmation", emailBody));

        await Task.CompletedTask;
    }

    public async Task ClearUnConfirmedUsersAsync()
    {
        var limit = DateTime.UtcNow.AddHours(-24);
        await _userManager.Users
            .Where(x => x.EmailConfirmed == false && limit >= x.CreatedAt)
            .ExecuteDeleteAsync();
    }

    private static string GenerateRefreshToken()
        => Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
}
