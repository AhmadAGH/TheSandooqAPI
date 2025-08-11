using System.Security.Claims;

namespace TheSandooqAPI.Extensions
{
    public static class FirebaseAuthExtensions
    {
        public static string? GetFirebaseUid(this ClaimsPrincipal user)
        {
            return user.FindFirst("firebase_uid")?.Value;
        }

        public static string? GetUserId(this ClaimsPrincipal user)
        {
            return user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }

        public static string? GetUserEmail(this ClaimsPrincipal user)
        {
            return user.FindFirst(ClaimTypes.Email)?.Value;
        }

        public static string? GetUserName(this ClaimsPrincipal user)
        {
            return user.FindFirst(ClaimTypes.Name)?.Value;
        }

        public static bool IsAuthenticated(this ClaimsPrincipal user)
        {
            return user.Identity?.IsAuthenticated == true && !string.IsNullOrEmpty(user.GetUserId());
        }
    }
}

