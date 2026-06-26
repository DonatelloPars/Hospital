using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Models
{
    public class TestResult
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public int TestId { get; set; }
        public int Score { get; set; }
        public DateTime CompletedAt { get; set; }
    }
}
