using ECommerce;
using Hangfire;
using HangfireBasicAuthenticationFilter;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDependences(builder.Configuration);


builder.Host.UseSerilog((context, configuration) => configuration
    .MinimumLevel.Information()
    .WriteTo.Console()
);
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapScalarApiReference();
    app.MapOpenApi();
}

app.UseSerilogRequestLogging();

app.UseHttpsRedirection();

app.UseHangfireDashboard("/jobs", new DashboardOptions
{
    Authorization =
    [
        new HangfireCustomBasicAuthenticationFilter
        {
            User = app.Configuration.GetValue<string>("HangfireSetttings:UserName"),
            Pass = app.Configuration.GetValue<string>("HangfireSetttings:Password")
        }
    ],
    DashboardTitle = "E-Commerce Dashboard"
});

RecurringJob.AddOrUpdate<IAuthService>(
    "UnConfirmed",
    services => services.ClearUnConfirmedUsersAsync(),
    Cron.Daily
);
RecurringJob.AddOrUpdate<IOrderService>(
    "Cancelled",
    services => services.ClearCancelledOrdersAsync(),
    Cron.Daily
);
RecurringJob.AddOrUpdate<ICartService>(
    "CleanUpCart",
    services => services.CleanUpAsync(),
    Cron.Daily
);

app.UseAuthorization();

app.MapControllers();

//app.UseStaticFiles();
app.MapStaticAssets();

app.UseExceptionHandler();

app.Run();
