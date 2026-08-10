using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Syncortex.EdTech.Repository
{
    public  class TokenAuthenticationMiddleware : IMiddleware
    {

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            // Your authentication logic here

            // Your authentication logic here

            // Check if token exists in the request headers or query string
            string token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            if (string.IsNullOrEmpty(token))
            {
                context.Response.StatusCode = 401; // Unauthorized
                return;
            }

            // Validate the token and extract claims
            ClaimsPrincipal principal;
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                   // IssuerSigningKey = "secret key for test the .net core", // Replace with your signing key
                    ValidateIssuer = false,
                    ValidateAudience = false
                };

                principal = handler.ValidateToken(token, validationParameters, out _);
            }
            catch (Exception)
            {
                context.Response.StatusCode = 401; // Unauthorized
                return;
            }


            // Set the authenticated user principal in the HttpContext
            context.User = principal;

            // Call the next middleware in the pipeline
            await next(context);
        }
    }
}
