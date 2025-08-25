using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamC_
{
    internal class FinalExam
    {
        public static FinalExam CreateFinalExam(StartCtreatExam exam)
        {
            Console.Clear();
            int TimeOfExam = exam.Duration;
            List<int> MSQMarks = new List<int>();
            List<int> TrueOrFlaseMarks = new List<int>();
            List<string?> TrueOrFalseQuestionBody = new List<string?>();
            List<bool> TrueOrFalseRightAnswer = new List<bool>();
            List<string?> MSQRightAnswer = new List<string?>();
            List<string?> MSQQuestionBody = new List<string?>();
            List<string?> Choices = new List<string?>();
            for (int i = 1; i <= exam.NumberOfQuestions; i++)
            {
                int QuestionType;
                Console.WriteLine($"Question Number {i}");
                do
                {
                    Console.WriteLine("Please Enter The Type Of The Questions (1 for True | Flase ||| 2 For MSQ)");
                }
                while (!int.TryParse(Console.ReadLine(), out QuestionType) || (QuestionType != 1 && QuestionType != 2));
                if (QuestionType == 1)
                {
                    TrueOrFalse trueOrFalse = (TrueOrFalse)new TrueOrFalse().CreateQuestion();
                    TrueOrFalseQuestionBody.Add(trueOrFalse.BodyOfTheQuestion);
                    TrueOrFalseRightAnswer.Add(trueOrFalse.RightAnswer);
                    TrueOrFlaseMarks.Add(trueOrFalse.Mark);
                    Console.Clear();
                }
                else
                {
                    Console.Clear();
                    MSQQuestion msq = (MSQQuestion)new MSQQuestion().CreateQuestion();
                    MSQMarks.Add(msq.Mark);
                    MSQQuestionBody.Add(msq.BodyOfTheQuestion);
                    MSQRightAnswer.Add(msq.RightAnswer);
                    Choices.Add(msq.FirstChoce);
                    Choices.Add(msq.SecondChoice);
                    Choices.Add(msq.ThirdChoice);
                    Choices.Add(msq.FourthChoice);
                }
            }
            Console.Clear();
            return new FinalExam
            {
                TrueOrFalseQuestionBody = TrueOrFalseQuestionBody,
                TrueOrFalseRightAnswer = TrueOrFalseRightAnswer,
                MSQRightAnswer = MSQRightAnswer,
                MSQQuestionBody = MSQQuestionBody,
                MSQMarks = MSQMarks,
                TrueOrFlaseMarks = TrueOrFlaseMarks,
                Choices = Choices,
                Duration = TimeOfExam

            };
        }
        public List<string?> TrueOrFalseQuestionBody = new List<string?>();
        public List<bool> TrueOrFalseRightAnswer = new List<bool>();
        public List<string?> MSQRightAnswer = new List<string?>();
        public List<string?> MSQQuestionBody = new List<string?>();
        public List<string?> Choices = new List<string?>();
        public List<int> MSQMarks = new List<int>();
        public List<int> TrueOrFlaseMarks = new List<int>();
        public int Duration { get; set; }
        }
}
