using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.DTOs
{
    public class WorkspaceDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Type { get; set; } = null!;

        public int Capacity { get; set; }

        public decimal HourlyRate { get; set; }

        public bool IsActive { get; set; }
    }
}
