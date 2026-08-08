using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.DTOs
{
    public class BookingDTO
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int WorkspaceId { get; set; }

        public DateOnly BookingDate { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = null!;
    }
}
