namespace ExamC_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Subject Math = new Subject();
            Math.SubjectExam();
            Console.WriteLine();
            Console.WriteLine("Enter Any Key To Next Exam");
            Console.ReadKey();
            Subject Physics = new Subject();
            Physics.SubjectExam();
        }
    }
}
