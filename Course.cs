using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Reflection.Metadata.BlobBuilder;

namespace FinalProject_DSTALGO
{
    internal class Course
    {
        public const double FeePerUnit = 1000;

        public int TeacherID { get; set; }
        public string CourseCode { get; set; }
        public string CourseName { get; set; }
        public int Units { get; set; }
        public int MaxSlots { get; set; }
        public DateTime Schedule { get; set; }
        public string CourseRoom { get; set; }
        public StackADT<Students> AcceptedStudents { get; set; } = new StackADT<Students>(100);

        public QueueADT<Students> PendingStudents = new QueueADT<Students>(100);


        public Course(int TeacherID, string Code, string Name, string Room, int Units, int Slots, DateTime ScheduleCourse)
        {
            this.TeacherID = TeacherID;
            CourseCode = Code; //DSTALGO
            CourseName = Name; //Student Name
            CourseRoom = Room; //Data Structures & Algorithms
            this.Units = Units; //Course Unit
            this.MaxSlots = Slots; //Check maxmimum slots
            this.Schedule = ScheduleCourse; //Schedule & Time of Course
        }

        public bool IsFull()
        {
            return AcceptedStudents.Count() >= MaxSlots;
        }

        public bool HasStudent(Students student)
        {
            return PendingStudents.FindIndex(student) != -1 || AcceptedStudents.Find(student) != -1;
        }

        public void EnrollStudent(Students student)
        {
            PendingStudents.Enqueue(student);
        }

        public void AcceptStudent(Students student)
        {
            AcceptedStudents.Push(student);
            student.Balance += Units * FeePerUnit;
        }

        public bool DropStudent(Students student)
        {
            if (AcceptedStudents.Find(student) != -1)
            {
                StackADT<Students> Temp = new StackADT<Students>(AcceptedStudents.Count());
                while (AcceptedStudents.Peek() != student)
                {
                    Temp.Push(AcceptedStudents.Pop());
                }
                AcceptedStudents.Pop();
                while (!Temp.IsEmpty())
                {
                    AcceptedStudents.Push(Temp.Pop());
                }
                student.Balance -= Units * FeePerUnit;
                return true;
            }

            bool Found = false;
            int PendingCount = PendingStudents.Count();
            for (int i = 0; i < PendingCount; i++)
            {
                Students kid = PendingStudents.Dequeue();
                if (kid == student)
                {
                    Found = true;
                }
                else
                {
                    PendingStudents.Enqueue(kid);
                }
            }
            return Found;
        }

    }
}
