
using HesnicalTask.Domain.Entities.Payments;

namespace HesnicalTask.Domain.Entities.Users
{
    public class User
    {
        public long Id { get; set; }

        public string Name { get; set; }

        public long? SubscriptionId { get; set; }

        public Subscription Subscription { get; set; }
        public ICollection<Wallet> Wallets { get; set; }
        public ICollection<Subscription> Subscriptions { get; set; }
        public ICollection<Payment> Payments { get; set; }
    }
}
