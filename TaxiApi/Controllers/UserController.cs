using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using TaxiApi.Controllers.DTO;
using TaxiApi.Services;
using TaxiApi.Utils;

namespace TaxiApi.Controllers
{
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly ILogger<UserController> _logger;
        private readonly UserService _userService;
        private readonly JwtService _jwtService;
        private readonly AuthentificationService _authentificationService;
        private readonly string _adminSecretKey;

        public UserController(IConfiguration configuration,
            ILogger<UserController> logger,
            UserService userService,
            JwtService jwtService,
            AuthentificationService authentificationService)
        {
            _adminSecretKey = configuration["Admin:SecretKey"] ?? throw new ArgumentNullException("Admin:SecretKey");

            _logger = logger;
            _userService = userService;
            _jwtService = jwtService;
            _authentificationService = authentificationService;
        }

        [HttpPost]
        [Route("user/register")]
        public IResult Register(RegisterDto dto)
        {
            var existingUser = _userService.GetByEmail(dto.Email);
            if (existingUser != null)
            {
                return Results.BadRequest("User already exist");
            }
            var createdUser = _userService.Register(dto.Email, dto.Password, dto.Name, dto.IsDriver);
            var token = _jwtService.GenerateToken(createdUser.Id, createdUser.Email, createdUser.Role.ToString());

            return Results.Ok(new
            {
                token,
                user = new { createdUser.Id, createdUser.Email, createdUser.FullName, createdUser.Role }
            });
        }

        [HttpPost]
        [Route("user/signin")]
        public IResult SignIn(SignInDto dto)
        {
            var userByEmail = _userService.GetByEmail(dto.Email);
            if (userByEmail == null)
            {
                return Results.NotFound("userNotFound");
            }
            if (userByEmail.PasswordHash != PasswordHelper.HashPassword(dto.Password))
            {
                return Results.NotFound("wrong password");
            }
            var token = _jwtService.GenerateToken(userByEmail.Id, userByEmail.Email, userByEmail.Role.ToString());

            return Results.Ok(new
            {
                token,
                user = new { userByEmail.Id, userByEmail.Email, userByEmail.FullName, userByEmail.Role }
            });
        }

        [HttpGet]
        [Authorize]
        [Route("user/loggedInUser")]
        public IResult LoggedInUser()
        {
            var currentUser = _authentificationService.GetCurrentUser();
            if (currentUser == null)
            {
                return Results.NotFound("user not loggedIn");
            }

            return Results.Ok(new
            {
                user = new { currentUser.Id, currentUser.Email, currentUser.FullName, currentUser.Role }
            });
        }

        [HttpPost]
        [Authorize]
        [Route("user/logout")]
        public IResult Logout()
        {
            _authentificationService.SignOut();
            return Results.Ok();
        }

        [HttpPost]
        [Authorize]
        [Route("user/location")]
        public IResult UpdateLocation(string newLocation)
        {
            var currentUser = _authentificationService.GetCurrentUser();
            if (currentUser == null)
            {
                return Results.NotFound("user not loggedIn");
            }
            _userService.UpdateLocation(currentUser, newLocation);
            return Results.Ok(new
            {
                user = new { currentUser.Id, currentUser.Email, currentUser.FullName, currentUser.Role }
            });
        }
        [HttpGet]
        [Authorize]
        [Route("user/getLocation")]
        public IResult GetLocation()
        {
            var currentUser = _authentificationService.GetCurrentUser();
            if (currentUser == null)
            {
                return Results.NotFound("user not loggedIn");
            }
            return Results.Ok(new
            {
                user = new { currentUser.Id, currentUser.Location }
            });
        }

    }
}
