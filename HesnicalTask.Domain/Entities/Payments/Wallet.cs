using HesnicalTask.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HesnicalTask.Domain.Entities.Payments
{
    public class Wallet : BaseEntity<long>
    {
        public long UserId { get; set; }

        public decimal Balance { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; }

        public User User { get; set; }
    }
}
