using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamC_
{
    internal class MSQQuestion:Question
    {
        public override Question CreateQuestion()
        {
            Console.Clear();
            Console.WriteLine("MSQ Question");
            base.CreateQuestion();
            string? FirstChoice, SecondChoice, ThirdChoice, FourthChoice;
            do
            {
                Console.WriteLine("Please Enter the Choice Number 1 : ");
                FirstChoice = Console.ReadLine();
            }
            while (string.IsNullOrWhiteSpace(FirstChoice));
            do
            {
                Console.WriteLine("Please Enter the Choice Number 2 : ");
                SecondChoice = Console.ReadLine();
            }
            while (string.IsNullOrWhiteSpace(SecondChoice));
            do
            {
                Console.WriteLine("Please Enter the Choice Number 3 : ");
                ThirdChoice = Console.ReadLine();
            }
            while (string.IsNullOrWhiteSpace(ThirdChoice));
            do
            {
                Console.WriteLine("Please Enter the Choice Number 4 : ");
                FourthChoice = Console.ReadLine();
            }
            while (string.IsNullOrWhiteSpace(FourthChoice));
            int RightAnswer;
            do
            {
                Console.WriteLine("Please Enter the Right Answer id (1 | 2 | 3 | 4) : ");
            }
            while (!int.TryParse(Console.ReadLine(), out RightAnswer) || (RightAnswer != 1 && RightAnswer != 2 && RightAnswer != 3 && RightAnswer != 4));
            return new MSQQuestion
            {
                BodyOfTheQuestion = this.BodyOfTheQuestion,
                Mark = this.Mark,
                FirstChoce = FirstChoice,
                SecondChoice = SecondChoice,
                ThirdChoice = ThirdChoice,
                FourthChoice = FourthChoice,
                RightAnswer = RightAnswer == 1 ? FirstChoice : RightAnswer == 2 ? SecondChoice : RightAnswer == 3 ? ThirdChoice : FourthChoice,
            };
        }
        public string? FirstChoce { get; set; }
        public string? SecondChoice { get; set; }
        public string? ThirdChoice { get; set; }
        public string? FourthChoice { get; set; }
        public string? RightAnswer { get; set; }
    }
}
