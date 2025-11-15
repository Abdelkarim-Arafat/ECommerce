namespace ECommerce.Authentication.Filters;

// you pass a permission name
// this permission string becomes the policy name
// that the framework uses to decide whether a request is authorized.
// So this attribute is just a shorthand for applying a permission policy.
public class HasPermissionAttribute(string permission) : AuthorizeAttribute(permission)
{

}


// how it work ?? 
// 1 - ASP.NET Core sees the attribute → looks for an authorization policy named "Orders.Read".
// 2 - PermissionAuthorizationPolicyProvider creates that policy dynamically with a PermissionRequirement("Orders.Read").
// 3 - The system runs PermissionAuthorizationHandler for that requirement.
// 4 - The handler checks if the user has a claim like: