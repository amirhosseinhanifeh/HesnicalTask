using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HesnicalTask.Domain.Entities.Reservation
{
    public class Seat:BaseEntity<long>
    {

        public bool IsVip { get; set; }

        public bool IsReserved { get; set; }

        public long? UserId { get; set; }

        public DateTime? ReservedAt { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; } = null!;

        public void Reserve(long userId)
        {
            IsReserved = true;
            UserId = userId;
            ReservedAt = DateTime.UtcNow;
        }
    }
}
