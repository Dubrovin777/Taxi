using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using TaxiApi.Controllers.DTO;
using TaxiApi.Services;
using TaxiApi.Utils;

namespace TaxiApi.Controllers
{
    [ApiController]
    public class DriverController : ControllerBase
    {
        private readonly ILogger<UserController> _logger;
        private readonly UserService _userService;
        private readonly JwtService _jwtService;
        private readonly RidesService _ridesService;
        private readonly AuthentificationService _authentificationService;
        private readonly string _adminSecretKey;

        public DriverController(IConfiguration configuration,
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
            _ridesService = ridesService;
            _authentificationService = authentificationService;
        }

        [HttpPost]
        [Authorize]
        [Route("drivers/markAsFinished")]
        public IResult MarkAsFinished(string rideId)
        {
            var loggedInUser = _authentificationService.GetCurrentUser();
            if (loggedInUser == null || loggedInUser.Role != Models.UserRole.Driver)
            {
                return Results.BadRequest("not driver");
            }
            if (!Guid.TryParse(rideId, out Guid rideGuid))
            {
                return Results.BadRequest("bad rideId");
            }
            var ride = _ridesService.GetRideById(rideGuid);
            if (ride == null)
            {
                return Results.BadRequest("ride not found");
            }
            if (ride.DriverId != loggedInUser.Id)
            {
                return Results.BadRequest("not your drive");

            }
            var isSuccess = _ridesService.MarkAsFinished(ride, loggedInUser);
            return Results.Ok(isSuccess);
        }

        [HttpPost]
        [Authorize]
        [Route("drivers/acceptRide")]
        public IResult AcceptRide(string rideId)
        {
            var loggedInUser = _authentificationService.GetCurrentUser();
            if (loggedInUser == null || loggedInUser.Role != Models.UserRole.Driver)
            {
                return Results.BadRequest("not admin");
            }
            if (!Guid.TryParse(rideId, out Guid rideGuid))
            {
                return Results.BadRequest("bad rideId");
            }

            var ride = _ridesService.GetRideById(rideGuid);
            if (ride == null)
            {
                return Results.BadRequest("ride not found");
            }
            var isSuccess = _ridesService.AttachDriver(ride, loggedInUser);
            return Results.Ok(isSuccess);
        }

        [HttpGet]
        [Authorize]
        [Route("drivers/drives")]
        public IResult GetDrivesList()
        {
            var loggedInUser = _authentificationService.GetCurrentUser();
            if (loggedInUser == null || loggedInUser.Role != Models.UserRole.Driver)
            {
                return Results.BadRequest("not driver");
            }

            var rides = _ridesService.GetAllRidesByDriver(loggedInUser);
            return Results.Ok(rides.Select(r => new { pickupAddress = r.PickupAddress, dropoffAddress = r.DropoffAddress, status = r.Status }));
        }
    }
}
