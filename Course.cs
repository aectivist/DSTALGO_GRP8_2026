using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject_DSTALGO
{
    internal class Course<T>
    {
        int TeacherID { get; set; }
        public string CourseCode { get; set; }
        public string CourseName { get; set; }
        public int Units { get; set; }
        public int MaxSlots { get; set; }
        public DateTime Schedule { get; set; }
        public string CourseRoom { get; set; }
        public T[] AcceptedStudents { get; set; }

        public ListArrayADT<Students> EnrolledStudent = new ListArrayADT<Students>(100);
        SISProc SIS = new SISProc();

        public Course(int TeacherID)
        {
            try
            {
                Console.Write("Enter Course Code: ");
                string Code = Console.ReadLine();
                Console.Write("\nEnter Course Name: ");
                string Name = Console.ReadLine();
                Console.Write("\nEnter Course Room: ");
                string Room = Console.ReadLine();
                Console.Write("\nEnter Course Units: ");
                int Units = int.Parse(Console.ReadLine());
                Console.Write("\nEnter Maximum Slots: ");
                int Slots = int.Parse(Console.ReadLine());
                Console.Write("\nEnter Course Schedule (MM/DD/YYYY HH:MM): ");
                DateTime ScheduleCourse = DateTime.Parse(Console.ReadLine());

                this.TeacherID = TeacherID;
                CourseCode = Code; //DSTALGO
                CourseName = Name; //Student Name
                CourseRoom = Room; //Data Structures & Algorithms
                this.Units = Units; //Course Unit
                this.MaxSlots = Slots; //Check maxmimum slots
                this.Schedule = ScheduleCourse; //Schedule & Time of Course
            } catch (Exception ex)
            {
                Console.Clear();
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        public bool IsFull()
        {
            return EnrolledStudent.Count() >= MaxSlots;
        }

        public void EnrollStudent(Students student)
        {
            SIS.EnrolledStudent.Add(student);
        }

        public void DropStudent(Students student)
        {
            int index = SIS.EnrolledStudent.Find(student);
            if (index != -1)
            {
                SIS.EnrolledStudent.Remove(index);
            }
        }

    }
}
