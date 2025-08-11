using System.Security.Claims;
using TheSandooqAPI.Services;

namespace TheSandooqAPI.Middleware
{
    public class FirebaseAuthMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<FirebaseAuthMiddleware> _logger;

        public FirebaseAuthMiddleware(RequestDelegate next, ILogger<FirebaseAuthMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, IFirebaseAuthService firebaseAuthService)
        {
            var token = ExtractTokenFromHeader(context);

            if (!string.IsNullOrEmpty(token))
            {
                try
                {
                    var firebaseToken = await firebaseAuthService.VerifyIdTokenAsync(token);
                    var user = await firebaseAuthService.GetOrCreateUserAsync(firebaseToken);

                    // Create claims for the authenticated user
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, user.Id),
                        new Claim(ClaimTypes.Email, user.Email),
                        new Claim(ClaimTypes.Name, user.FullName),
                        new Claim("firebase_uid", firebaseToken.Uid)
                    };

                    var identity = new ClaimsIdentity(claims, "Firebase");
                    context.User = new ClaimsPrincipal(identity);

                    _logger.LogDebug("User authenticated: {UserId}", user.Id);
                }
                catch (UnauthorizedAccessException ex)
                {
                    _logger.LogWarning(ex, "Authentication failed for token");
                    // Don't set user, let the controller handle authorization
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during Firebase authentication");
                    // Don't set user, let the controller handle authorization
                }
            }

            await _next(context);
        }

        private string? ExtractTokenFromHeader(HttpContext context)
        {
            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
            if (authHeader != null && authHeader.StartsWith("Bearer "))
            {
                return authHeader.Substring("Bearer ".Length).Trim();
            }
            return null;
        }
    }
}

