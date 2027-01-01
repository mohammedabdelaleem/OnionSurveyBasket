namespace PresentationLayer.Filters;

public class HasPermissionAttribute(string permission) : AuthorizeAttribute(permission)
{
}
