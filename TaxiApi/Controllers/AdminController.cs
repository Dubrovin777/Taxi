using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using TaxiApi.Controllers.DTO;
using TaxiApi.Services;
using TaxiApi.Utils;

namespace TaxiApi.Controllers
{
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly ILogger<UserController> _logger;
        private readonly UserService _userService;
        private readonly JwtService _jwtService;
        private readonly RidesService _rideService;
        private readonly AuthentificationService _authentificationService;
        private readonly string _adminSecretKey;

        public AdminController(IConfiguration configuration,
            ILogger<UserController> logger,
            UserService userService,
            JwtService jwtService,
            RidesService ridesService,
            AuthentificationService authentificationService)
        {
            _adminSecretKey = configuration["Admin:SecretKey"] ?? throw new ArgumentNullException("Admin:SecretKey");

            _logger = logger;
            _userService = userService;
            _jwtService = jwtService;
            _rideService = ridesService;
            _authentificationService = authentificationService;
        }



        [HttpGet]
        [Authorize]
        [Route("admin/userById")]
        public IResult GetUserById(string id)
        {
            var currentUser = _authentificationService.GetCurrentUser();
            if (currentUser == null)
            {
                return Results.NotFound("user not loggedIn");
            }
            if (currentUser.Role != Models.UserRole.Admin)
            {
                return Results.Forbid();
            }
            if (!Guid.TryParse(id, out Guid userId))
            {
                return Results.BadRequest("bad id");

            }
            var userById = _userService.GetById(userId);
            return Results.Ok(new
            {
                user = new { userById.Id, userById.Email, userById.FullName, userById.Role }
            });
        }

        [HttpGet]
        [Authorize]
        [Route("admin/allUsers")]
        public IResult GetAllUsers()
        {
            var currentUser = _authentificationService.GetCurrentUser();
            if (currentUser == null)
            {
                return Results.NotFound("user not loggedIn");
            }
            if (currentUser.Role != Models.UserRole.Admin)
            {
                return Results.NotFound("user not admin");
            }
            var users = _userService.GetAllUsers();
            var usersDto = users.Select(user => new
            {
                user = new { user.Id, user.Email, user.FullName, user.Role }
            });
            return Results.Ok(usersDto);
        }

        [HttpGet]
        [Authorize]
        [Route("admin/deleteUser")]
        public IResult DeleteUserById(string id)
        {
            var currentUser = _authentificationService.GetCurrentUser();
            if (currentUser == null)
            {
                return Results.NotFound("user not loggedIn");
            }
            if (currentUser.Role != Models.UserRole.Admin)
            {
                return Results.Forbid();
            }
            if (!Guid.TryParse(id, out Guid userId))
            {
                return Results.BadRequest("bad id");

            }
            var isDeleted = _userService.DeleteById(userId);
            return Results.Ok(new
            {
                isDeleted = isDeleted
            });
        }

        [HttpPost]
        [Route("admin/register")]
        public IResult Register(RegisterAdminDto dto, string? secretKey)
        {
            var isUserCanCreateAdmin = secretKey == _adminSecretKey;
            if (!isUserCanCreateAdmin)
            {
                return Results.Forbid();
            }
            var existingUser = _userService.GetByEmail(dto.Email);
            if (existingUser != null)
            {
                return Results.BadRequest("User already exist");
            }
            var createdUser = _userService.RegisterAdmin(dto.Email, dto.Password, dto.Name);
            var token = _jwtService.GenerateToken(createdUser.Id, createdUser.Email, createdUser.Role.ToString());

            return Results.Ok(new
            {
                token,
                user = new { createdUser.Id, createdUser.Email, createdUser.FullName, createdUser.Role }
            });
        }

        [HttpPost]
        [Authorize]
        [Route("admin/attachDriverToRide")]
        public IResult AttachDriverToRide(string rideId, string driverId)
        {
            var loggedInUser = _authentificationService.GetCurrentUser();
            if (loggedInUser == null || loggedInUser.Role != Models.UserRole.Admin)
            {
                return Results.BadRequest("not admin");
            }
            if (!Guid.TryParse(rideId, out Guid rideGuid))
            {
                return Results.BadRequest("bad rideId");
            }
            if (!Guid.TryParse(driverId, out Guid driverGuid))
            {
                return Results.BadRequest("bad driverId");
            }
            var ride = _rideService.GetRideById(rideGuid);
            if (ride == null)
            {
                return Results.BadRequest("ride not found");
            }
            var driver = _userService.GetById(driverGuid);
            if (driver == null)
            {
                return Results.BadRequest("driver not found");
            }
            var isSuccess = _rideService.AttachDriver(ride, driver);
            return Results.Ok(isSuccess);
        }

        [HttpGet]
        [Route("admin/refundRide")]
        public IResult RefundRide(string id)
        {
            var currentUser = _authentificationService.GetCurrentUser();
            if (currentUser == null)
            {
                return Results.BadRequest("user not found");

            }
            if (!Guid.TryParse(id, out var guid))
            {
                return Results.BadRequest("bad id");
            }
            var ride = _rideService.GetRideById(guid);
            if (ride == null || ride.ClientId != currentUser.Id)
            {
                return Results.BadRequest("bad ride");
            }
            _rideService.RefundRide(ride);

            return Results.Ok();
        }
        [HttpGet]
        [Route("admin/getRidesList")]
        public IResult GetList()
        {
            var currentUser = _authentificationService.GetCurrentUser();
            if (currentUser == null)
            {
                return Results.BadRequest("user not found");

            }
            var rides = _rideService.GetAllRides();
            return Results.Ok(new
            {
                rides
            });
        }
       
    }
}
