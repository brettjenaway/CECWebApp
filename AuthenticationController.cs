using CECWebApp.API.Helpers;
using CECWebApp.API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CECWebApp.Domain.Entities;
using CECWebApp.Domain.Interfaces;

namespace CECWebApp.API.Controllers
{
    [Route("api/authentication")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        // inject IConfiguration
        private readonly IConfiguration _configuration;
        private readonly IWebAppUserRepository _webAppUserRepository;
        private readonly ILogger<AuthenticationController> _logger;
        public AuthenticationController(IConfiguration configuration, IWebAppUserRepository webAppUserRepository, ILogger<AuthenticationController> logger)
        {
            _configuration = configuration;
            _webAppUserRepository = webAppUserRepository;
            _logger = logger;
        }
        
        // request body for authentication - displayed in client for user input
        public class AuthenticationRequestBody
        {
            public string? UserName { get; set; }
            public string? Password { get; set; }
        }

        // authentication method
        [HttpPost("authenticate")]
        public async Task<ActionResult<string>> Authenticate(AuthenticationRequestBody authenticationRequestBody)
        {
            try {
                // validate username and password
                var user = await ValidateUserCredentialsAsync(authenticationRequestBody.UserName, authenticationRequestBody.Password);

                if (user == null)
                {
                    _logger.LogInformation($"User with username : {authenticationRequestBody.UserName} was not found.");
                    return Unauthorized();
                }

                // create security key
                var securityKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_configuration["Authentication:SecretForKey"]!));

                // create signing credentials
                var signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

                // add claims - user information stored in token
                var claimsForToken = new List<Claim>
                {
                    new Claim("sub", user.UserId.ToString()),
                    new Claim("full_name", user.UserFullName),
                    new Claim("role", user.UserRole)
                };

                // create JWT security token
                var jwtSecurityToken = new JwtSecurityToken(
                    _configuration["Authentication:Issuer"],
                    _configuration["Authentication:Audience"],
                    claimsForToken,
                    DateTime.UtcNow,
                    DateTime.UtcNow.AddHours(1),
                    signingCredentials);

                // convert JWT security token to string
                var tokenToBeReturned = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);

                // return token (valid for 1 hour) with 200 message
                return Ok(tokenToBeReturned);
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"Exception while authenticating user with username : {authenticationRequestBody.UserName}.", ex);
                return StatusCode(500, "A problem happened while handling your request.");
            }

        }

        // registration method
        [HttpPost("register")]
        public async Task<ActionResult> Register(RegisterWebAppUserDto registerWebAppUserDto)
        {
            try {
                // check if username is already in the CECWebApp database
                if (await _webAppUserRepository.IsUserNameExistAsync(registerWebAppUserDto.WebAppUserName))
                {
                    _logger.LogInformation($"Username with username : {registerWebAppUserDto.WebAppUserName} already exists.");
                    return BadRequest("Username is already taken.");
                }

                // create salt and hashed password for new user
                var (salt, hashedPassword) = PasswordHelper.HashPassword(registerWebAppUserDto.UserPassword);

                // create test admin user
                if (registerWebAppUserDto.WebAppUserName == "testAdminUser1")
                {
                    // create new user
                    var newAdminUser = new WebAppUser
                    {
                        WebAppUserName = registerWebAppUserDto.WebAppUserName,
                        UserPasswordHash = hashedPassword,
                        UserPasswordSalt = salt,
                        WebAppUserFullName = registerWebAppUserDto.WebAppUserFullName,
                        WebAppUserRoleId = 2 // register as an admin user
                    };

                    // add new admin user to the repository
                    await _webAppUserRepository.AddWebAppUserAsync(newAdminUser);

                    // save changes to the CECWebApp database
                    await _webAppUserRepository.SaveChangesAsync();

                    return Ok(new { Message = "Admin user registration is successful." });
                }
                
                // create new user
                var newUser = new WebAppUser
                {
                    WebAppUserName = registerWebAppUserDto.WebAppUserName,
                    UserPasswordHash = hashedPassword,
                    UserPasswordSalt = salt,
                    WebAppUserFullName = registerWebAppUserDto.WebAppUserFullName,
                    WebAppUserRoleId = 1 // register as a member user by default
                };

                // add new user to the repository
                await _webAppUserRepository.AddWebAppUserAsync(newUser);

                // save changes to the CECWebApp database
                await _webAppUserRepository.SaveChangesAsync();

                return Ok(new { Message = "User registration is successful." });
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"Exception while registering user with username : {registerWebAppUserDto.WebAppUserName}.", ex);
                return StatusCode(500, "A problem happened while handling your request.");
            }
        }
        
        // validate user credentials
        private async Task<WebAppUserDto?> ValidateUserCredentialsAsync(string? userName, string? password)
        {
            // check if username or password is empty
            if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(password))
            {
                return null;
            }

            // obtain user from CECWebApp database using the input username
            var userFromDB = await _webAppUserRepository.GetWebAppUserByUserNameAsync(userName);

            // check if username in CECWebApp database
            if (userFromDB == null)
            {
                return null;
            }

            // create hashed password from input password
            var (salt, hashedPassword) = PasswordHelper.HashPassword(password, userFromDB.UserPasswordSalt);

            // check if input password matches password in CECWebApp database
            if (hashedPassword != userFromDB.UserPasswordHash)
            {
                return null;
            }

            // check if role is null
            var roleName = userFromDB.WebAppUserRole?.UserRoleName ?? "MemberUser";

            return new WebAppUserDto(userFromDB.WebAppUserId, userFromDB.WebAppUserName, userFromDB.WebAppUserFullName, roleName);

        }
    }
}
