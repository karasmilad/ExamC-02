using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamC_
{
    internal class Question
    {
        public virtual Question CreateQuestion()
        {
            string? body;
            int mark;
            do
            {
                Console.WriteLine($"Please Enter The Mark Of The Question : ");
            }
            while (!int.TryParse(Console.ReadLine(), out mark) || mark! < 0);
            do
            {
                Console.WriteLine($"Please Enter The Body Of The Question : ");
                body = Console.ReadLine();
            }
            while (string.IsNullOrEmpty(body) || body?.Length < 5 || int.TryParse(body, out _));
            this.BodyOfTheQuestion = body;
            this.Mark = mark;
            return this;
        }
        public string? BodyOfTheQuestion { get; set; }
        public int Mark { get; set; }
    }
}
