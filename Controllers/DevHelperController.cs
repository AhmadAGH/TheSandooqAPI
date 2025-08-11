using System.Text;
using FirebaseAdmin.Auth;
using Google.Apis.Auth.OAuth2.Responses;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using JsonElement = System.Text.Json.JsonElement;

namespace TheSandooqAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DevHelperController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public DevHelperController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpPost("generate-test-token")]
    public async Task<IActionResult> GenerateTestToken([FromBody] string userId)
    {
        if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") != "Development")
        {
            return NotFound();
        }

        // Create a custom Firebase token for testing
        var auth = FirebaseAuth.DefaultInstance;
        var customToken = await auth.CreateCustomTokenAsync(userId);
        
        // Step 2: Exchange custom token for ID token using Firebase REST API
        var httpClient = new HttpClient( );
        var firebaseApiKey = _configuration.GetValue<string>("FirebaseWebApiKey");
            
        var exchangeRequest = new
        {
            token = customToken,
            returnSecureToken = true
        };

        var json = JsonConvert.SerializeObject(exchangeRequest);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
            
        var response = await httpClient.PostAsync(
            $"https://identitytoolkit.googleapis.com/v1/accounts:signInWithCustomToken?key={firebaseApiKey}",
            content );

        if (response.IsSuccessStatusCode)
        {
            var responseJson = await response.Content.ReadAsStringAsync();
            var tokenResponse = JsonConvert.DeserializeObject<FirebaseTokenResponse>(responseJson);
            var idToken = tokenResponse?.IdToken;

            return Ok(new { 
                idToken = $"Bearer {idToken}",
                message = "Use this ID token in Swagger Authorization header as 'Bearer {idToken}'" 
            });
        }
        else
        {
            var error = await response.Content.ReadAsStringAsync();
            return BadRequest($"Failed to exchange custom token: {error}");
        }
    }
}