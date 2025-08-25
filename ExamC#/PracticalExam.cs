using ExamC_;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamC_
{
    internal class PracticalExam
    {
        public static PracticalExam CreatePracticalExam(StartCtreatExam exam)
        {
            int TimeOfExam = exam.Duration;
            Console.Clear();
            List<string?> MSQRightAnswer = new List<string?>();
            List<string?> MSQQuestionBody = new List<string?>();
            List<int> MSQMarks = new List<int>();
            List<string?> Choices = new List<string?>();

            for (int i = 1; i <= exam.NumberOfQuestions; i++)
            {
                Console.Clear();
                Console.WriteLine($"Question Number {i}");
                MSQQuestion msq = (MSQQuestion)new MSQQuestion().CreateQuestion();
                MSQMarks.Add(msq.Mark);
                MSQQuestionBody.Add(msq.BodyOfTheQuestion);
                MSQRightAnswer.Add(msq.RightAnswer);
                Choices.Add(msq.FirstChoce);
                Choices.Add(msq.SecondChoice);
                Choices.Add(msq.ThirdChoice);
                Choices.Add(msq.FourthChoice);
            }
            Console.Clear();
            return new PracticalExam
            {
                MSQRightAnswer = MSQRightAnswer,
                MSQQuestionBody = MSQQuestionBody,
                MSQMarks = MSQMarks,
                Choices = Choices,
                Duration = TimeOfExam
            };
        }
        public List<string?> MSQRightAnswer = new List<string?>();
        public List<string?> MSQQuestionBody = new List<string?>();
        public List<string?> Choices = new List<string?>();
        public List<int> MSQMarks = new List<int>();
        public int Duration { get; set; }
    }
}