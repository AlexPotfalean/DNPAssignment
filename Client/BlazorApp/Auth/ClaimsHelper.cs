using System.Security.Claims;

namespace BlazorApp.Auth;

public static class ClaimsHelper
{
    // Returns the id of the logged in user, or null if nobody is logged in
    public static int? GetUserId(this ClaimsPrincipal principal)
    {
        if (principal.Identity is null || !principal.Identity.IsAuthenticated)
        {
            return null;
        }

        string? value = principal.Claims.FirstOrDefault(c => c.Type == "Id")?.Value;
        return int.TryParse(value, out int id) ? id : null;
    }
}
