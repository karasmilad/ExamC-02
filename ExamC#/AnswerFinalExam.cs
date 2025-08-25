using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamC_
{
    internal class AnswerFinalExam : FinalExam
    {
        public static AnswerFinalExam TakeAnswerFromFinalExam(FinalExam finalExam)
        {
            int TimeOfExam = finalExam.Duration;
            DateTime DeadLineInMin = DateTime.Now.AddMinutes(TimeOfExam);
            TimeSpan remainingTime = DeadLineInMin - DateTime.Now;
            int Score = 0;
            List<bool> UserTrueOrFalseAnswer = new List<bool>();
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
            if (finalExam.TrueOrFalseQuestionBody.Count > 0)
            {
                for (int i = 0; i < finalExam.TrueOrFalseQuestionBody.Count; i++)
                {
                    Console.Clear();
                    Console.WriteLine("True | False Question");
                    bool RightAnswer;
                    int temp;
                    Console.WriteLine($"Question Number {i + 1} : {finalExam.TrueOrFalseQuestionBody[i]}     (Mark : {finalExam.TrueOrFlaseMarks[i]})");
                    do
                    {
                        Console.WriteLine("Please Enter the Right Answer id (1 For True | 2 For False)");
                    }
                    while (!int.TryParse(Console.ReadLine(), out temp) || (temp != 1 && temp != 2));
                    RightAnswer = temp == 1 ? true : false;
                    UserTrueOrFalseAnswer.Add(RightAnswer);
                    if (UserTrueOrFalseAnswer[i] == (finalExam.TrueOrFalseRightAnswer[i]))
                    {
                        Score += finalExam.TrueOrFlaseMarks[i];
                    } 
                }
                Console.Clear();
            }
            Console.Clear();
            if (finalExam.MSQQuestionBody.Count > 0)
            {
                for (int i = 0; i < finalExam.MSQQuestionBody.Count; i++)
                {
                    Console.WriteLine("MSQ Question");
                    Console.WriteLine($"Question Number {i + 1} : {finalExam.MSQQuestionBody[i]}    (Mark : {finalExam.MSQMarks[i]})");
                    Console.WriteLine($"(1)-{finalExam.Choices[i]}");
                    Console.WriteLine($"(2)-{finalExam.Choices[i + 1]}");
                    Console.WriteLine($"(3)-{finalExam.Choices[i + 2]}");
                    Console.WriteLine($"(4)-{finalExam.Choices[i + 3]}");
                    int answer;
                    do
                    {
                        Console.WriteLine($"Enter The Right Answer By ID ( 1 | 2 | 3 | 4 )");
                    }
                    while (!int.TryParse(Console.ReadLine(), out answer) || answer > 4 || answer < 1);
                    if (answer == 1)
                        UserMSQAnswer.Add(finalExam.Choices[i]);
                    else if (answer == 2)
                        UserMSQAnswer.Add(finalExam.Choices[i + 1]);
                    else if (answer == 3)
                        UserMSQAnswer.Add(finalExam.Choices[i + 2]);
                    else
                        UserMSQAnswer.Add(finalExam.Choices[i + 3]);
                    if (string.Equals(UserMSQAnswer[i], (finalExam.MSQRightAnswer[i])))
                    {
                        Score += finalExam.MSQMarks[i];
                    }
                } 
            }
            Console.Clear();
            if (finalExam.TrueOrFalseQuestionBody.Count > 0)
            {
                Console.WriteLine("---------------------");
                Console.WriteLine("True Or False Answers");
                Console.WriteLine("---------------------");
                for (int i = 0; i < UserTrueOrFalseAnswer.Count; i++)
                {
                    Console.WriteLine("------------------");
                    Console.WriteLine($"The Question Number {i + 1} is : {finalExam.TrueOrFalseQuestionBody[i]}      (Mark : {finalExam.TrueOrFlaseMarks[i]})");
                    Console.WriteLine($"Your Answer : {UserTrueOrFalseAnswer[i]}");
                    Console.WriteLine($"The Right Answer : {finalExam.TrueOrFalseRightAnswer[i]}");
                }
            }

            if (finalExam.MSQQuestionBody.Count > 0)
            {
                Console.WriteLine("-----------");
                Console.WriteLine("MSQ Answers");
                Console.WriteLine("-----------");
                for (int i = 0; i < UserMSQAnswer.Count; i++)
                {
                    Console.WriteLine("------------------");
                    Console.WriteLine($"The Question Number {i + 1} is : {finalExam.MSQQuestionBody[i]}      (Mark : {finalExam.MSQMarks[i]})");
                    Console.WriteLine($"Your Answer : {UserMSQAnswer[i]}");
                    Console.WriteLine($"The Right Answer : {finalExam.MSQRightAnswer[i]}");
                } 
            }
            Console.WriteLine();
            Console.WriteLine($"Your Total Score is : {Score}");
            Console.WriteLine();
            Console.WriteLine($"The Remaining Time is : {remainingTime.Minutes} Minutes and {remainingTime.Seconds} Seconds"); 
            return new AnswerFinalExam
            { 
                UserTrueOrFalseAnswer = UserTrueOrFalseAnswer,
                UserMSQAnswer = UserMSQAnswer
            };
        }
        public List<bool> UserTrueOrFalseAnswer = new List<bool>();
        public List<string?> UserMSQAnswer = new List<string?>();
    }
}