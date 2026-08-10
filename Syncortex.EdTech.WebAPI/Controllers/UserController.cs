using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Net.Http.Headers;
using Syncortex.EdTech.DTOs.Product;
using Syncortex.EdTech.DTOs.User;
using Syncortex.EdTech.Repository.Models;
using Syncortex.EdTech.Services.User.Interface;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Category = Syncortex.EdTech.DTOs.Product.Category;

namespace Syncortex.EdTech.WebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private IConfiguration _config;
        public UserController(IUserService userService, IConfiguration config)
        {
            _userService = userService;
            _config = config;
        }
        
        [Route("SignUp")]
        [HttpPost]
        public bool SignUp([FromBody] Syncortex.EdTech.Repository.Models.User user)
        {
            var result = _userService.AddUser(user);
            return result;
        }
        [AllowAnonymous]
        [HttpGet]
        [Route("ForgotPassword")]
        public bool ForgotPassword(string EmailAddress)
        {
            var result = _userService.ForgotPassword(EmailAddress);
            return result;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("SiginWithGoogle")]
        public bool SiginWithGoogle(string EmailAddress)
        {
            var result = _userService.ForgotPassword(EmailAddress);
            return result;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("GenerateToken")]
        public async Task<IActionResult> GenerateToken([FromBody] Login user)
        {
            if ( user != null && user.Email != null && user.Password != null && user.Email !="" && user.Password!="")
            {
                var result = _userService.Login(user);

                if (result.Email != null)
                {
                    //create claims details based on the user information
                    var claims = new[] {
                        new Claim("Email", user.Email)
                    };

                    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
                    var signIn = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                    var token = new JwtSecurityToken(
                        _config["Jwt:Issuer"],
                        _config["Jwt:Audience"],
                        claims,
                        expires: DateTime.UtcNow.AddHours(1),
                        signingCredentials: signIn);
                    return Ok(new JwtSecurityTokenHandler().WriteToken(token));

                }
                else
                {
                    return BadRequest("Invalid credentials");
                }
            }
            else
            {
                return BadRequest("Username or Password missing");
            }
        }

        [HttpGet]
        [Route("UserProfile")]

        public UserProfile UserProfile()
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var _bearer_token = Request.Headers[HeaderNames.Authorization].ToString().Replace("Bearer ", "");
            var parsedToken = tokenHandler.ReadJwtToken(_bearer_token);

            var ab = parsedToken.ToString().Split('.');
            // Get the email claim
            var emailClaim = parsedToken.Claims.ToList();
            var emailID = emailClaim.Where(x => x.Type == "Email").Select(x => x.Value).FirstOrDefault();
            var userProfile = _userService.GetUserProfile(emailID);
            return userProfile;
        }

        [Route("AddOrUpdateMember")]
        [HttpPost]
        public bool MemberSignUp([FromBody] Syncortex.EdTech.Repository.Models.Members member)
        {
            var result = _userService.AddMember(member);
            return result;
        }

        [HttpGet]
        [Route("GetAllMembers")]

        public List<MembersDTO> Members()
        {

            var members = _userService.GetAllMembers();
            return members;
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("DeleteMember")]

        public bool DeleteMember(int MemberId)
        {
            var result = _userService.DeleteMember(MemberId);
            return result;
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("ChangePassword")]

        public bool ChangePassword(string Password)
        {

            var tokenHandler = new JwtSecurityTokenHandler();
            var _bearer_token = Request.Headers[HeaderNames.Authorization].ToString().Replace("Bearer ", "");
            var parsedToken = tokenHandler.ReadJwtToken(_bearer_token);

            var ab = parsedToken.ToString().Split('.');
            // Get the email claim
            var emailClaim = parsedToken.Claims.ToList();
            var emailID = emailClaim.Where(x => x.Type == "Email").Select(x => x.Value).FirstOrDefault();
            bool isPasswordUpdated = _userService.ChangePassword(emailID, Password);
            return isPasswordUpdated;
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("MembersOnlineRegistration")]
        public bool MembersOnlineRegistration([FromBody] Syncortex.EdTech.Repository.Models.Members member)
        {
            var result = _userService.AddMember(member);
            return result;
        }
    }
}
