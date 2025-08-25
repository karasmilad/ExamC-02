using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamC_
{
    internal class AnswersPracticalExam : PracticalExam
    {
        public static void TakeAnswerFromPracticalExam(PracticalExam practicalExam)
        {
            int TimeOfExam = practicalExam.Duration;
            DateTime DeadLineInMin = DateTime.Now.AddMinutes(TimeOfExam);
            TimeSpan remainingTime = DeadLineInMin - DateTime.Now;
            List<string?> UserMSQAnswer = new List<string?>();
            Task.Run(() => //Help from Chat GPT on how to make time go down
            {
                while (DateTime.Now < DeadLineInMin)
                {
                    remainingTime = DeadLineInMin - DateTime.Now;
                    Task.Delay(1000).Wait();
                }
                Environment.Exit(0);
            });
            for (int i = 0; i < practicalExam.MSQQuestionBody.Count; i++)
            {
                Console.Clear();
                Console.WriteLine("MSQ Question");
                Console.WriteLine($"Question Number {i + 1}");
                Console.WriteLine($" {practicalExam.MSQQuestionBody[i]} (Mark:{practicalExam.MSQMarks[i]})");
                Console.WriteLine($"(1)- {practicalExam.Choices[i]}");
                Console.WriteLine($"(2)- {practicalExam.Choices[i + 1]}");
                Console.WriteLine($"(3)- {practicalExam.Choices[i + 2]}");
                Console.WriteLine($"(4)- {practicalExam.Choices[i + 3]}");
                int answer;
                do
                {
                    Console.WriteLine($"Enter The Right Answer By ID ( 1 | 2 | 3 | 4 )");
                }
                while (!int.TryParse(Console.ReadLine(), out answer) || answer > 4 || answer < 1);
                if (answer == 1)
                    UserMSQAnswer.Add(practicalExam.Choices[i]);
                else if (answer == 2)
                    UserMSQAnswer.Add(practicalExam.Choices[i + 1]);
                else if (answer == 3)
                    UserMSQAnswer.Add(practicalExam.Choices[i + 2]);
                else
                    UserMSQAnswer.Add(practicalExam.Choices[i + 3]);
            }
            Console.Clear();
            Console.WriteLine("------ The Result of The Exam is ------");
            for (int i = 0; i < UserMSQAnswer.Count; i++)
            {
                Console.WriteLine("------------------");
                Console.WriteLine($"Question Number {i + 1} : {practicalExam.MSQQuestionBody[i]} (Mark : {practicalExam.MSQMarks[i]})");
                Console.WriteLine($"Your Answer : {UserMSQAnswer[i]}");
                Console.WriteLine($"The Right Answer : {practicalExam.MSQRightAnswer[i]}");
            }
            Console.WriteLine();
            Console.WriteLine($"The Remaining Time is : {remainingTime.Minutes} Minutes and {remainingTime.Seconds} Seconds");

        }
    }
}
