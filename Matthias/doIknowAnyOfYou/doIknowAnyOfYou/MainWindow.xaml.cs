using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Net.Http;
using System.Text;
using System.Windows;
using Discord.Rest;
using Newtonsoft.Json.Linq;
using System.Net;

public class DiscordGuild
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Icon { get; set; }

    public string IconUrl =>
        !string.IsNullOrEmpty(Icon)
        ? $"https://cdn.discordapp.com/icons/{Id}/{Icon}.png"
        : "https://cdn.discordapp.com/embed/avatars/0.png"; // Default fallback avatar

    public override string ToString() => Name;
}


namespace doIknowAnyOfYou
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<DiscordGuild> Guilds { get; set; }
        public DiscordGuild SelectedGuild { get; set; }


        private const string DiscordClientId = "x"; // Replace with your Client ID
        private const string DiscordClientSecret = "x"; // Replace with your Client Secret
                                                                                 // Ensure this matches EXACTLY what's in your Discord App's OAuth2 Redirect URIs
        private const string RedirectUri = "x/";
        private const string GuildsScope = "guilds"; // Scope for accessing server list

        private DiscordRestClient _discordClient;

        public MainWindow()
        {
            InitializeComponent();
            Guilds = new ObservableCollection<DiscordGuild>();
            DataContext = this;
        }

        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            string authorizationCode = null;
            HttpListener httpListener = null;

            try
            {
                httpListener = new HttpListener();
                httpListener.Prefixes.Add(RedirectUri);
                httpListener.Start();
                Debug.WriteLine("HttpListener started, waiting for callback...");

                string authUrl = $"https://discord.com/api/oauth2/authorize?client_id={DiscordClientId}&redirect_uri={Uri.EscapeDataString(RedirectUri)}&response_type=code&scope={GuildsScope}";

                Process.Start(new ProcessStartInfo(authUrl) { UseShellExecute = true });

                var context = await httpListener.GetContextAsync(); 
                var request = context.Request;
                authorizationCode = request.QueryString["code"];

                string responseString;
                if (!string.IsNullOrWhiteSpace(authorizationCode))
                {
                    responseString = "<html><body><h1>Authorization successful!</h1><p>You can close this browser window/tab now.</p></body></html>";
                    Debug.WriteLine($"Authorization code received: {authorizationCode}");
                }
                else
                {
                    string error = request.QueryString["error"];
                    string errorDescription = request.QueryString["error_description"];
                    responseString = $"<html><body><h1>Authorization Failed</h1><p>Error: {error}</p><p>{errorDescription}</p><p>Please try logging in again.</p></body></html>";
                    Debug.WriteLine($"OAuth callback error: {error} - {errorDescription}");
                }

                byte[] buffer = Encoding.UTF8.GetBytes(responseString);
                context.Response.ContentLength64 = buffer.Length;
                var output = context.Response.OutputStream;
                await output.WriteAsync(buffer, 0, buffer.Length);
                output.Close(); 
            }
            catch (HttpListenerException hlex)
            {
                MessageBox.Show($"HttpListener error: {hlex.Message}\n\nThis could be due to another application using the port {new Uri(RedirectUri).Port}, or insufficient permissions. Try running as administrator or choosing a different port.", "Login Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred during login setup: {ex.Message}", "Login Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            finally
            {
                if (httpListener != null && httpListener.IsListening)
                {
                    httpListener.Stop();
                    httpListener.Close(); // Release the resource
                    Debug.WriteLine("HttpListener stopped.");
                }
            }

            if (string.IsNullOrWhiteSpace(authorizationCode))
            {
                MessageBox.Show("Login cancelled or failed to get authorization code from Discord.", "Login Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                string accessToken = await GetAccessTokenAsync(authorizationCode);

                if (string.IsNullOrWhiteSpace(accessToken))
                {
                    MessageBox.Show("Failed to obtain access token from Discord.", "Login Failed", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Step 6: Initialize Discord Client & Get Guilds
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

                    var response = await client.GetAsync("https://discord.com/api/users/@me/guilds");
                    string json = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        JArray guilds = JArray.Parse(json);
                        Guilds.Clear();

                        foreach (var guild in guilds)
                        {
                            var discordGuild = new DiscordGuild
                            {
                                Id = guild["id"]?.ToString(),
                                Name = guild["name"]?.ToString(),
                                Icon = guild["icon"]?.ToString()
                            };

                            Guilds.Add(discordGuild);
                        }


                        MessageBox.Show($"Successfully logged in! Found {Guilds.Count} servers.", "Login Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show($"Failed to fetch guilds: {response.StatusCode}\n{json}", "API Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }

            }
            catch (HttpRequestException httpEx)
            {
                MessageBox.Show($"A network error occurred: {httpEx.Message}\n\nPlease check your internet connection and Discord API status.", "Network Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred after obtaining the code: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task<string> GetAccessTokenAsync(string code)
        {
            using (HttpClient httpClient = new HttpClient())
            {
                var content = new FormUrlEncodedContent(new[]
                {
                new KeyValuePair<string, string>("client_id", DiscordClientId),
                new KeyValuePair<string, string>("client_secret", DiscordClientSecret),
                new KeyValuePair<string, string>("grant_type", "authorization_code"),
                new KeyValuePair<string, string>("code", code),
                new KeyValuePair<string, string>("redirect_uri", RedirectUri) // Must match
            });
                HttpResponseMessage response = await httpClient.PostAsync("https://discord.com/api/oauth2/token", content);
                string responseString = await response.Content.ReadAsStringAsync(); // Read content regardless of status for debugging

                if (response.IsSuccessStatusCode)
                {
                    JObject jsonResponse = JObject.Parse(responseString);
                    return jsonResponse["access_token"]?.ToString();
                }
                else
                {
                    Debug.WriteLine($"Token exchange failed: {response.StatusCode}");
                    Debug.WriteLine($"Response content: {responseString}");
                    return null;
                }
            }
        }

        private void servers_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            //here I would like to list the members
            // found out this is impossible with outh2, fuck this
            MessageBox.Show(SelectedGuild.Name);
        }
    }
}