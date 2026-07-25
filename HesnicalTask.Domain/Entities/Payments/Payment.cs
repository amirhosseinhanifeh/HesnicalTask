using HesnicalTask.Domain.Entities.Users;

namespace HesnicalTask.Domain.Entities.Payments
{
    public class Payment : BaseEntity<long>
    {
        public long UserId { get; set; }

        public string RefrenceCode { get; set; }

        public PaymentStatus Status { get; set; }

        public DateTime ConfirmedAt { get; set; }

        public User User { get; set; }

        public void Confirm()
        {
            if (Status == PaymentStatus.Confirmed)
                throw new Exception("Payment already confirmed.");

            Status = PaymentStatus.Confirmed;
            ConfirmedAt = DateTime.UtcNow;
        }
    }
    public enum PaymentStatus : short
    {
        Pending = 0,

        Confirmed = 1,

        Failed = 2,

        Cancelled = 3
    }
}
