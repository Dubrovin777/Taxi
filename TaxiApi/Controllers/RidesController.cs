using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using TaxiApi.Controllers.DTO;
using TaxiApi.Services;
using TaxiApi.Utils;

namespace TaxiApi.Controllers
{
    [ApiController]
    public class RidesController : ControllerBase
    {
        private readonly ILogger<UserController> _logger;
        private readonly UserService _userService;
        private readonly JwtService _jwtService;
        private readonly RidesService _ridesService;
        private readonly AuthentificationService _authentificationService;
        private readonly string _adminSecretKey;

        public RidesController(IConfiguration configuration,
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
        [Route("rides/create")]
        public IResult CreateRide(CreateRideDto dto)
        {
            var currentUser = _authentificationService.GetCurrentUser();
            if (currentUser == null)
            {
                return Results.BadRequest("user not found");

            }
            var newRide = _ridesService.CreateRide(currentUser, dto.PickupLocation, dto.DropOffLocation);

            return Results.Ok(new
            {
                newRide
            });
        }
        [HttpGet]
        [Route("rides/getById")]
        public IResult GetById(string id)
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
            var ride = _ridesService.GetRideById(guid);
            return Results.Ok(new
            {
                ride
            });
        }

        [HttpGet]
        [Route("rides/cancel")]
        public IResult CancelRide(string id)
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
            var ride = _ridesService.GetRideById(guid);
            if (ride == null || ride.ClientId != currentUser.Id)
            {
                return Results.BadRequest("bad ride");
            }
            _ridesService.CancelRide(ride);

            return Results.Ok();
        }
        [HttpGet]
        [Route("rides/pay")]
        public IResult PayRide(string id)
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
            var ride = _ridesService.GetRideById(guid);
            if (ride == null || ride.ClientId != currentUser.Id)
            {
                return Results.BadRequest("bad ride");
            }
            _ridesService.PayRide(ride);

            return Results.Ok();
        }

        [HttpGet]
        [Route("rides/getList")]
        public IResult GetList()
        {
            var currentUser = _authentificationService.GetCurrentUser();
            if (currentUser == null)
            {
                return Results.BadRequest("user not found");

            }
            var rides = _ridesService.GetAllRidesByUser(currentUser);
            return Results.Ok(new
            {
                rides
            });
        }
        [HttpGet]
        [Route("rides/getListWithoutDriver")]
        public IResult GetListWithoutDriver()
        {
            var currentUser = _authentificationService.GetCurrentUser();
            if (currentUser == null)
            {
                return Results.BadRequest("user not found");

            }
            var rides = _ridesService.GetRidesWithourDriver();
            return Results.Ok(new
            {
                rides
            });
        }
    }
}
