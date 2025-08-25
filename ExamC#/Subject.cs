using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamC_
{
    internal class Subject
    {
        public int SubjectId { get; set; }
        public string? SubjectName { get; set; }
        public void SubjectExam()
        {
            StartCtreatExam exam = new StartCtreatExam();
            exam = exam.StartCreateExam();
            if (exam.ExamType == 1)
            {
                StartExam.StartTheExam(exam);
            }
            else
            {
                StartExam.StartTheExam(exam);
            }
        }

    }
}
