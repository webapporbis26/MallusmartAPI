using Syncortex.EdTech.Services.User.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Syncortex.EdTech.DTOs.User;

namespace Syncortex.EdTech.Services.User
{
    public class EmailService: IEmailService
    {
       public bool sentEmail(UserProfile profile)
        {
            //sent email here
            SendEmail("princetomy12@gmail.com",profile.Email,"Password Recovery", profile.Password);
            return true;
        }

        public static void SendEmail(string from, string to, string subject, string body)
        {
            // Configure the SMTP client
            using (SmtpClient client = new SmtpClient("smtp.example.com", 587))
            {
                client.EnableSsl = true; // Enable SSL/TLS encryption if required
                client.UseDefaultCredentials = false; // If your SMTP server requires authentication, set this to false and provide credentials
                client.Credentials = new NetworkCredential("your_username", "your_password"); // Provide your username and password

                // Create the email message
                MailMessage mailMessage = new MailMessage(from, to, subject, body);
                mailMessage.IsBodyHtml = true; // Set to true if the body contains HTML

                // Send the email
                try
                {
                    client.Send(mailMessage);
                    Console.WriteLine("Email sent successfully.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Failed to send email. Error message: " + ex.Message);
                }
            }
        }
    }
}
