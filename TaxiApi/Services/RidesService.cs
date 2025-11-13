using TaxiApi.Models;
using TaxiApi.Utils;

namespace TaxiApi.Services
{
    public class RidesService
    {
        private readonly ApplicationDbContext _db;
        private readonly IHttpContextAccessor _contextAccessor;

        public RidesService(IHttpContextAccessor contextAccessor, ApplicationDbContext db)
        {
            _contextAccessor = contextAccessor;
            _db = db;
        }

        public Ride? GetRideById(Guid id)
        {
            var ride = _db.Rides.FirstOrDefault(u => u.Id == id);
            return ride;
        }
        public IReadOnlyCollection<Ride> GetAllRidesByUser(User user)
        {
            return _db.Rides.Where(r => r.ClientId == user.Id).ToList();
        }
        public IReadOnlyCollection<Ride> GetAllRidesByDriver(User driver)
        {
            return _db.Rides.Where(r => r.DriverId == driver.Id).ToList();
        }
        public IReadOnlyCollection<Ride> GetAllRides()
        {
            return _db.Rides.ToList();
        }
        public IReadOnlyCollection<Ride> GetRidesWithourDriver()
        {
            return _db.Rides.Where(x=>x.DriverId == null).ToList();
        }
        public bool AttachDriver(Ride ride, User driver)
        {
            ride.DriverId = driver.Id;
            _db.Update(ride);
            _db.SaveChanges();
            return true;
        }
        public bool MarkAsFinished(Ride ride, User driver)
        {
            ride.Status = RideStatus.Done;
            _db.Update(ride);
            _db.SaveChanges();
            return true;
        }
        public bool CancelRide(Ride ride)
        {
            ride.Status = RideStatus.Cancel;
            _db.Update(ride);
            _db.SaveChanges();
            return true;
        }
        public bool PayRide(Ride ride)
        {
            ride.PaymentStatus = PaymentStatus.Paid;
            _db.Update(ride);
            _db.SaveChanges();
            return true;
        }
        public bool RefundRide(Ride ride)
        {
            ride.PaymentStatus = PaymentStatus.Refund;
            _db.Update(ride);
            _db.SaveChanges();
            return true;
        }

        public Ride CreateRide(User user, string pickup, string dropOff)
        {
            var ride = new Ride
            {
                Id = Guid.NewGuid(),
                PickupAddress = pickup,
                DropoffAddress = dropOff,
                ClientId = user.Id,
            };

            _db.Rides.Add(ride);
            _db.SaveChanges();
            return ride;
        }
    }
}
