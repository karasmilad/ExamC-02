using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamC_
{
    internal class StartExam
    {
        public static void StartTheExam(StartCtreatExam startCtreat)
        {
            string? StartOrNot;
            FinalExam finalExam = new FinalExam();
            PracticalExam practicalExam = new PracticalExam();
            if (startCtreat.ExamType == 1)
            {
                practicalExam = PracticalExam.CreatePracticalExam(startCtreat);
            }
            else
            {
                finalExam = FinalExam.CreateFinalExam(startCtreat);
            }
            do
            {
                Console.WriteLine($"Do You Want To Start Exam (Y|N) ");
                StartOrNot = Console.ReadLine()?.ToUpper();
            }
            while (StartOrNot != "Y" && StartOrNot != "N");
            Console.Clear();
            if (StartOrNot == "Y")
            {
                if (startCtreat.ExamType == 1)
                {
                    AnswersPracticalExam.TakeAnswerFromPracticalExam(practicalExam);
                }
                else
                {
                    AnswerFinalExam.TakeAnswerFromFinalExam(finalExam);
                }
            }
            else
            {
                Console.WriteLine("Thank You");
            }
        }
    }
}
