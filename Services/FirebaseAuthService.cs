using FirebaseAdmin.Auth;
using Microsoft.EntityFrameworkCore;
using TheSandooqAPI.Data;
using TheSandooqAPI.Models;

namespace TheSandooqAPI.Services
{
    public class FirebaseAuthService : IFirebaseAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<FirebaseAuthService> _logger;

        public FirebaseAuthService(ApplicationDbContext context, ILogger<FirebaseAuthService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<FirebaseToken> VerifyIdTokenAsync(string idToken)
        {
            try
            {
                var decodedToken = await FirebaseAuth.DefaultInstance.VerifyIdTokenAsync(idToken);
                return decodedToken;
            }
            catch (FirebaseAuthException ex)
            {
                _logger.LogError(ex, "Firebase token verification failed");
                throw new UnauthorizedAccessException("Invalid Firebase token", ex);
            }
        }

        public async Task<ApplicationUser> GetOrCreateUserAsync(FirebaseToken firebaseToken)
        {
            var firebaseUid = firebaseToken.Uid;
            var email = firebaseToken.Claims.TryGetValue("email", out var emailClaim) ? emailClaim.ToString() : "";
            var name = firebaseToken.Claims.TryGetValue("name", out var nameClaim) ? nameClaim.ToString() : "";

            // Try to get existing user
            var existingUser = await GetUserByFirebaseUidAsync(firebaseUid);
            if (existingUser != null)
            {
                // Update user info if needed
                if (existingUser.Email != email || existingUser.FullName != name)
                {
                    existingUser.Email = email;
                    if (!string.IsNullOrEmpty(name))
                    {
                        existingUser.FullName = name;
                    }
                    await UpdateUserAsync(existingUser);
                }
                return existingUser;
            }

            // Create new user
            return await CreateUserAsync(firebaseUid, email, name);
        }

        public async Task<ApplicationUser?> GetUserByFirebaseUidAsync(string firebaseUid)
        {
            return await _context.ApplicationUsers
                .FirstOrDefaultAsync(u => u.Id == firebaseUid);
        }

        public async Task<ApplicationUser> CreateUserAsync(string firebaseUid, string email, string fullName)
        {
            var user = new ApplicationUser
            {
                Id = firebaseUid,
                Email = email,
                FullName = fullName,
                EmailConfirmed = true // Firebase handles email verification
            };

            _context.ApplicationUsers.Add(user);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Created new user with Firebase UID: {FirebaseUid}", firebaseUid);
            return user;
        }

        public async Task<ApplicationUser> UpdateUserAsync(ApplicationUser user)
        {
            _context.ApplicationUsers.Update(user);
            await _context.SaveChangesAsync();
            return user;
        }
    }
}

