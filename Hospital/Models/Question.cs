using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Models
{
    public class Question
    {
        public int Id { get; set; }
        public int TestId { get; set; }
        public string QuestionText { get; set; }
    }
}
