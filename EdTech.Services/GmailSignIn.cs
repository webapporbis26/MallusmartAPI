using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Gmail.v1;
using Google.Apis.Gmail.v1.Data;
using Google.Apis.Services;
namespace Syncortex.EdTech.Services
{
    public class GmailSignIn
    {
        public static GmailService Authenticate(string clientId, string clientSecret, string[] scopes)
        {
            var credential = GoogleWebAuthorizationBroker.AuthorizeAsync(
                new ClientSecrets
                {
                    ClientId = clientId,
                    ClientSecret = clientSecret
                },
                scopes,
                "user",
                System.Threading.CancellationToken.None).Result;

            // Create Gmail service
            var service = new GmailService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = "Your Application Name"
            });

            return service;
        }

        public static void SignIn()
        {
            string clientId = "YOUR_CLIENT_ID";
            string clientSecret = "YOUR_CLIENT_SECRET";
            string[] scopes = { GmailService.Scope.GmailReadonly };

            // Authenticate and sign in with Gmail
            var service = Authenticate(clientId, clientSecret, scopes);

            // Use Gmail service to access Gmail functionalities
            // For example, you can retrieve user's profile information
            Profile profile = service.Users.GetProfile("me").Execute();

            // Do something with the profile information
            Console.WriteLine("Signed in user: " + profile.EmailAddress);
        }
    }
}
