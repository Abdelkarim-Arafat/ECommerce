namespace ECommerce.Abstractions.Const;

public static class Permissions
{

    public static string Type { get; } = "permissions";


    public const string GetUsers = "users:read";
    public const string AddUsers = "users:add";
    public const string UpdateUsers = "users:update";

    public const string GetRoles = "roles:read";
    public const string AddRoles = "roles:add";
    public const string UpdateRoles = "roles:update";

    public const string GetCart = "cart:read";
    public const string AddCartItem = "cart:add";
    public const string updateCart = "cart:update";

    public const string GetCategory = "category:read";
    public const string AddCategory = "category:add";
    public const string updateCategory = "category:update";

    public const string GetOrder = "order:read";
    public const string AddOrder = "order:add";
    public const string updateOrder = "order:update";

    public const string GetProduct = "product:read";
    public const string AddProduct = "product:add";
    public const string updateProduct = "product:update";

    public static IList<string?> GetAllPermissions() =>
        typeof(Permissions).GetFields().Select(x => x.GetValue(x) as string).ToList();
}