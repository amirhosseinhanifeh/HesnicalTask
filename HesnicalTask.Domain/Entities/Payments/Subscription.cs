using HesnicalTask.Domain.Entities.Users;

namespace HesnicalTask.Domain.Entities.Payments
{
    public class Subscription :BaseEntity<long>
    {
        public string Name { get; set; }

        public ICollection<User> Buyers { get; set; }
        public ICollection<User> Users { get; set; }
    }
}
