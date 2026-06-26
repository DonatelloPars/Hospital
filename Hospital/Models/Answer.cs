using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Models
{
    public class Answer
    {
        public int Id { get; set; }
        public int QuestionId { get; set; }
        public string AnswerText { get; set; }
        public int IsCorrect { get; set; } // 1 или 0
    }
}
