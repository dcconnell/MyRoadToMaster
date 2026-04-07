// One-time utility to obtain a Gmail OAuth2 refresh token.
// Run this once: dotnet run --project tools/GetGmailRefreshToken
// Then store the refresh token in user secrets.
//
// Prerequisites:
//   In Google Cloud Console -> Credentials -> your OAuth client,
//   add  http://localhost  to "Authorized redirect URIs".

using System.Net;
using System.Text;
using System.Text.Json;
using Google.Apis.Gmail.v1;

const string RedirectUri = "http://localhost:8914/";
var scope = GmailService.Scope.GmailSend;

Console.WriteLine("=== Gmail OAuth2 Refresh Token Setup ===");
Console.WriteLine();
Console.Write("Enter Client ID: ");
var clientId = Console.ReadLine()?.Trim();
Console.Write("Enter Client Secret: ");
var clientSecret = Console.ReadLine()?.Trim();

if (string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(clientSecret))
{
    Console.WriteLine("Client ID and Secret are required.");
    return;
}

// Build the authorization URL
var authUrl = "https://accounts.google.com/o/oauth2/v2/auth"
    + $"?client_id={Uri.EscapeDataString(clientId)}"
    + $"&redirect_uri={Uri.EscapeDataString(RedirectUri)}"
    + "&response_type=code"
    + $"&scope={Uri.EscapeDataString(scope)}"
    + "&access_type=offline"
    + "&prompt=consent";

Console.WriteLine();
Console.WriteLine("Opening browser for authorization...");
Console.WriteLine("If the browser doesn't open, visit this URL manually:");
Console.WriteLine(authUrl);
Console.WriteLine();

// Try to open browser
try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(authUrl) { UseShellExecute = true }); }
catch { /* User can manually visit the URL */ }

// Start a local HTTP listener to catch the redirect
using var listener = new HttpListener();
listener.Prefixes.Add(RedirectUri);
listener.Start();
Console.WriteLine("Waiting for authorization callback...");

var context = await listener.GetContextAsync();
var code = context.Request.QueryString["code"];
var error = context.Request.QueryString["error"];

// Send a nice response to the browser
var responseHtml = string.IsNullOrEmpty(code)
    ? "<html><body><h2>Authorization failed.</h2><p>You can close this window.</p></body></html>"
    : "<html><body><h2 style='color:green;'>Authorization successful!</h2><p>You can close this window and return to the terminal.</p></body></html>";
var buffer = Encoding.UTF8.GetBytes(responseHtml);
context.Response.ContentType = "text/html";
context.Response.ContentLength64 = buffer.Length;
await context.Response.OutputStream.WriteAsync(buffer);
context.Response.Close();
listener.Stop();

if (string.IsNullOrEmpty(code))
{
    Console.WriteLine($"Authorization failed: {error}");
    return;
}

// Exchange the authorization code for tokens
Console.WriteLine("Exchanging code for tokens...");

using var http = new HttpClient();
var tokenResponse = await http.PostAsync("https://oauth2.googleapis.com/token",
    new FormUrlEncodedContent(new Dictionary<string, string>
    {
        ["code"] = code,
        ["client_id"] = clientId,
        ["client_secret"] = clientSecret,
        ["redirect_uri"] = RedirectUri,
        ["grant_type"] = "authorization_code"
    }));

var json = await tokenResponse.Content.ReadAsStringAsync();
if (!tokenResponse.IsSuccessStatusCode)
{
    Console.WriteLine($"Token exchange failed: {json}");
    return;
}

var tokenData = JsonDocument.Parse(json);
var refreshToken = tokenData.RootElement.GetProperty("refresh_token").GetString();

Console.WriteLine();
Console.WriteLine("=== YOUR REFRESH TOKEN ===");
Console.WriteLine(refreshToken);
Console.WriteLine("==========================");
Console.WriteLine();
Console.WriteLine("Now run:");
Console.WriteLine("  cd src/MyRoadToMaster.Web");
Console.WriteLine($"  dotnet user-secrets set \"Gmail:RefreshToken\" \"{refreshToken}\"");
