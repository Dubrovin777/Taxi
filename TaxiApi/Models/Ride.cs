namespace TaxiApi.Models
{
    public enum RideStatus
    {
        New,
        Done,
        Cancel
    }
    public enum PaymentStatus
    {
        NotPaid,
        Paid,
        Refund
    }
    public class Ride
    {
        public Guid Id { get; set; }
        public Guid? ClientId { get; set; }
        public Guid? DriverId { get; set; }
        public string PickupAddress { get; set; } = null!;
        public string DropoffAddress { get; set; } = null!;
        public RideStatus Status { get; set; } = RideStatus.New;
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.NotPaid;
    }
}
