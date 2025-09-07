using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;
public class AnyConstraint : IRouteConstraint
{
    public bool Match(HttpContext httpContext, IRouter route, string routeKey, RouteValueDictionary values, RouteDirection routeDirection)
    {
        if (httpContext == null || route == null || values == null)
        {
            return false; // Ensure that the parameters are not null
        }

        if (int.TryParse(values[routeKey]?.ToString(), out var intValue))
        {
            return intValue != 0;
        }
        return false;
 }
}