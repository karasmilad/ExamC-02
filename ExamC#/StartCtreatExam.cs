using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamC_
{
    internal class StartCtreatExam
    {
        public virtual StartCtreatExam StartCreateExam()
        {
            int examType;
            do
            {
                Console.Write($"Please Enter The Type Of Exam (1 for Practical | 2 for Final) : ");
            }
            while (!int.TryParse(Console.ReadLine(), out examType) || (examType != 1 && examType != 2));
            int Time;
            do
            {
                Console.Write($"Please Enter The Time Of Exam From (30 min to 180 min) : ");
            }
            while (!int.TryParse(Console.ReadLine(), out Time) || Time < 30 || Time > 180);
            int NumberOfQuestions;
            do
            {
                Console.Write($"Please Enter The Number Of Questions : ");
            }
            while (!int.TryParse(Console.ReadLine(), out NumberOfQuestions) || NumberOfQuestions <= 0);
            return new StartCtreatExam
            {
                ExamType = examType,
                NumberOfQuestions = NumberOfQuestions,
                Duration = Time,
            };
        }
        public int ExamType { get; set; }
        public int NumberOfQuestions { get; set; }
        public int Duration { get; set; }
    }
}
