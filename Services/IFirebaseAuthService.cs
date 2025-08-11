using FirebaseAdmin.Auth;
using TheSandooqAPI.Models;

namespace TheSandooqAPI.Services
{
    public interface IFirebaseAuthService
    {
        Task<FirebaseToken> VerifyIdTokenAsync(string idToken);
        Task<ApplicationUser> GetOrCreateUserAsync(FirebaseToken firebaseToken);
        Task<ApplicationUser?> GetUserByFirebaseUidAsync(string firebaseUid);
        Task<ApplicationUser> CreateUserAsync(string firebaseUid, string email, string fullName);
        Task<ApplicationUser> UpdateUserAsync(ApplicationUser user);
    }
}

