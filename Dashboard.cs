using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Reflection.Metadata.BlobBuilder;

namespace FinalProject_DSTALGO
{
    internal class Dashboard
    {
        /*
 SISProc.cs - Student Information System Process 
This should hold function, register, student information, etc. etc. etc.

This is our QueueADT

Functions:
- Login
- Register

Student
- view dashboard/profile
- browse student profile
- browse course offerrings
- enroll in/drop courses
- see available time slots
""" Example:
Hello Lastname, FirstName! d
Student Dashboard: 
1) View Profile
2) Course Offerings
3) Balance
4) Current Schedule

X) Exit
"""

Teacher
- view profile
- create/edit/delete course offerrings
""" Example:
Hello Lastname, FirstName!
Teacher Dashboard:
1) View Profile 
2) Class/Enrollment Details 
3) Student Management

X) Exit

TODOS:
    - STUDENTS: Course Offerings, Enrollment, and Schedule Management
    - TEACHERS: Teacher Login, Dashboard, and Other Functions
"""


 */

        
        private bool TeacherPerms = false;
        public void StudentDashboard(Students student)
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine($"Hello {student.LastName}, {student.FirstName}!");
                Console.WriteLine("STUDENT DASHBOARD");
                Console.WriteLine("1) View Profile");
                Console.WriteLine("2) Course Offerings");
                Console.WriteLine("3) Balance");
                Console.WriteLine("4) Current Schedule");
                Console.WriteLine("\nX) Logout");

                Console.Write("\nChoice: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    student.Output();
                    Console.ReadKey();
                }
                else if (choice == "2")
                {
                    Console.WriteLine("Course Offerings - Coming Soon");
                    Console.ReadKey();
                }
                else if (choice == "3")
                {
                    Console.WriteLine($"Current Balance: {student.Balance}");
                    Console.ReadKey();
                }
                else if (choice == "4")
                {
                    Console.WriteLine("Current Schedule - Coming Soon");
                    Console.ReadKey();
                }
                else if (choice.ToLower() == "x")
                {
                    Console.Clear();
                    new SISProc();
                }
            }
        }

        public void TeacherDashboard(Teachers teacher)
        {
            TeacherPerms = true;
            while (true)
            {
                Console.Clear();

                Console.WriteLine($"Hello {teacher.LastName}, {teacher.FirstName}!");
                Console.WriteLine("TEACHER DASHBOARD");
                Console.WriteLine("1) View Profile");
                Console.WriteLine("2) Class/Enrollment Details");
                Console.WriteLine("3) Student Management");
                Console.WriteLine("4) Current Schedule");
                Console.WriteLine("\nX) Logout");

                Console.Write("\nChoice: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.WriteLine($"\nStudent ID: {teacher.teacherId}");
                    Console.WriteLine($"Name: {teacher.FirstName} {teacher.LastName}");
                    Console.WriteLine($"Username: {teacher.Username}");
                    Console.WriteLine("Press any key...");
                    Console.ReadKey();
                }
                else if (choice == "2")
                {
                    try
                    {
                        Console.WriteLine("Are you creating or editting? (1: Creating, 2: Editting)");
                        string decision = Console.ReadLine();
                        if (decision == "1")
                        {
                            Courses(teacher.teacherId);
                        }
                        else if (decision == "2")
                        {
                            Console.WriteLine("FIX THIS ASAP");
                        }
                        
                    }
                    catch (Exception e)
                    {
                        Console.Clear();
                        Console.WriteLine($"{e.Message}");
                        Console.WriteLine("Please try again in a few.");

                    }
                    Console.ReadKey();
                }
                else if (choice == "3")
                {
                    Console.WriteLine("Student Management - Coming Soon");
                    Console.ReadKey();
                }
                else if (choice == "4")
                {
                    Console.WriteLine("Current Schedule - Coming Soon");
                    Console.ReadKey();
                }
                else if (choice.ToLower() == "x")
                {
                    Console.Clear();
                    new SISProc();
                }
            }
        }

        void Courses(int teacherId)
        {
            if (TeacherPerms)
            {
                Course courses = new Course(teacherId);
                Console.WriteLine("Editted!");

            }
            else
            {
                Console.WriteLine("Course Offerings - Coming Soon");
                Console.ReadKey();
            }
        }
    }
}
