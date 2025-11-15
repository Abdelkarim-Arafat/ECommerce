namespace ECommerce.Authentication.Filters;

//This is a requirement object (ASP.NET Core authorization works with requirements + handlers).
//It simply holds the permission name that needs to be satisfied.
//Example: If the controller has[HasPermission("Orders.Read")], then the requirement will hold "Orders.Read".
public class PermissionRequirement(string permission) : IAuthorizationRequirement
{
    public string Permission { get; } = permission;
}