using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamC_
{
    internal class TrueOrFalse:Question
    {
        public override Question CreateQuestion()
        {
            Console.Clear();
            Console.WriteLine("True | False Question");
            base.CreateQuestion();
            int RightAnswer;
            do
            {
                Console.WriteLine("Please Enter the Right Answer id (1 For True | 2 For False)");
            }
            while (!int.TryParse(Console.ReadLine(), out RightAnswer) || (RightAnswer != 1 && RightAnswer != 2));
            return new TrueOrFalse
            {
                RightAnswer = RightAnswer == 1 ? true : false,
                BodyOfTheQuestion = this.BodyOfTheQuestion,
                Mark = this.Mark
            };
        }
        public bool RightAnswer { get; set; }
    }
}
