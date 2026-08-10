using Azure.Core;
using Microsoft.Net.Http.Headers;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Syncortex.EdTech.Repository.Interface;
using Syncortex.EdTech.Repository.Models;
using Newtonsoft.Json.Linq;
using System.Globalization;

namespace Syncortex.EdTech.WebAPI.Middleware
{
    public class ApiKeyMiddleware
    {

        private readonly RequestDelegate _next;
        private readonly SyncortexAcademyContext _syncortexAcademyContext ;
        /// <summary>
        /// private
        /// </summary>

        const string API_KEY = "Api-Key";

        private readonly IUserRepository _repository;

        public ApiKeyMiddleware(RequestDelegate next)

        {

            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)

        {

            if (context.Request.Path != "/User/GenerateToken" && context.Request.Path != "/User/SignUp" && context.Request.Path != "/User/ForgotPassword" 
                && context.Request.Path != "/Product/GetAllProdutcs" && context.Request.Path != "/Product/GetAllCategories" && context.Request.Path != "/Product/SaveOrderDetails"
                && context.Request.Path != "/User/MembersOnlineRegistration" && context.Request.Path != "/Product/CustomerAddReviews" && context.Request.Path != "/Product/GetAllReviews")
            {
                var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
                
                // Check if header is missing or doesn't start with Bearer
                if (string.IsNullOrWhiteSpace(authHeader))
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsync("Authorization header missing or invalid");
                    return;
                }

                var _bearer_token = context.Request.Headers[HeaderNames.Authorization].ToString().Replace("Bearer ", "");
                
                if(_bearer_token.IsNullOrEmpty())
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Invalid Token");
                    return;
                }
               
                var tokenHandler = new JwtSecurityTokenHandler();
                if (!tokenHandler.CanReadToken(_bearer_token))
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsync("Invalid JWT format");
                    return;
                }
                // Read the token
                var parsedToken = tokenHandler.ReadJwtToken(_bearer_token);
                



                // Get the email claim
                var emailClaim = parsedToken.Claims.ToList();
                var emailID = emailClaim.Where(x => x.Type == "Email").Select(x=>x.Value).FirstOrDefault();
                var expiryTime = emailClaim.Where(x => x.Type == "exp").Select(x => x.Value).FirstOrDefault();
                var ticks = long.Parse(expiryTime);

                var tokenDate = DateTimeOffset.FromUnixTimeSeconds(ticks).UtcDateTime;

                var now = DateTime.Now.ToUniversalTime();

                var valid = tokenDate >= now;

                if(!valid)
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Token expired");
                    return;
                }
               

                if (emailID.IsNullOrEmpty())
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("UnAuthorized");
                    return;
                }
            }
            await _next(context);

        }
    }
}
