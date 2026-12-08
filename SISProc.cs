using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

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

namespace FinalProject_DSTALGO
{
    internal class SISProc 
    {
        private string CurrentLoginID { get; set; }

        //Student's Store
        public ListArrayADT<Students> StudentStore = new ListArrayADT<Students>(100);

        //Teacher's Store
        public ListArrayADT<Teachers> TeacherStore = new ListArrayADT<Teachers>(100);

        //Course Offerings Store
        public ListArrayADT<Course> CourseOfferings = new ListArrayADT<Course>(100);


        

        public SISProc() {
            Console.Clear();//in case the first didn't work

            Console.WriteLine("\u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m      \u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██\u001b[0;34m   \u001b[0;37m \u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██████\u001b[0m\n\u001b[0;34m▐\u001b[0;94m██\u001b[0;34m    \u001b[0;37m \u001b[0;34m▐\u001b[0;94m██\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██\u001b[0;34m    \u001b[0;37m      \u001b[0;34m▐\u001b[0;94m██ \u001b[0;34m▐\u001b[0;94m██\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██\u001b[0;34m    \u001b[0;37m \u001b[0;94m  \u001b[0;34m▐\u001b[0;94m██\u001b[0;34m  \u001b[0;37m \u001b[0;34m▐\u001b[0;94m██ \u001b[0;34m▐\u001b[0;94m██\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██\u001b[0;34m   \u001b[0;37m \u001b[0;34m▐\u001b[0;94m██\u001b[0;34m    \u001b[0;37m \u001b[0;34m▐\u001b[0;94m██ \u001b[0;34m▐\u001b[0;94m██\u001b[0m\n\u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m      \u001b[0;34m▐\u001b[0;94m██  \u001b[0;34m▐\u001b[0;94m█\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m \u001b[0;94m  \u001b[0;34m▐\u001b[0;94m██\u001b[0;34m  \u001b[0;37m \u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██\u001b[0;34m   \u001b[0;37m \u001b[0;34m▐\u001b[0;94m██ \u001b[0;34m▐\u001b[0;94m██\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██ \u001b[0;34m▐\u001b[0;94m██\u001b[0m\n\u001b[0;94m    \u001b[0;34m▐\u001b[0;94m██\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██\u001b[0;37m \u001b[0;94m    \u001b[0;34m▐\u001b[0;94m██\u001b[0;37m      \u001b[0;34m▐\u001b[0;94m██ \u001b[0;34m▐\u001b[0;94m██\u001b[0;37m \u001b[0;94m    \u001b[0;34m▐\u001b[0;94m██\u001b[0;37m \u001b[0;94m  \u001b[0;34m▐\u001b[0;94m██\u001b[0;34m  \u001b[0;37m \u001b[0;34m▐\u001b[0;94m██ \u001b[0;34m▐\u001b[0;94m██\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██\u001b[0;34m   \u001b[0;37m \u001b[0;34m▐\u001b[0;94m██  \u001b[0;34m▐\u001b[0;94m█\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██ \u001b[0;34m▐\u001b[0;94m██\u001b[0m\n\u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m      \u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m \u001b[0;94m  \u001b[0;34m▐\u001b[0;94m██\u001b[0;34m  \u001b[0;37m \u001b[0;34m▐\u001b[0;94m██ \u001b[0;34m▐\u001b[0;94m██\u001b[0;37m \u001b[0;34m▐\u001b[0;94m█████\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██████\u001b[0m");
            Console.WriteLine("Authors: Valdepenas, Baguyo, Reyes, Olaes");//place your names here
            Console.Write("\nWelcome to the Student Information System\nPlease select an option:\n1) Login\n2) Register\nx) Exit\nChoice: ");
            string choice = Console.ReadLine();
            Console.Clear();
            if (choice == "1")
            {
                //make sure to do try except
                Login();
            }
            else if (choice == "2")
            {
                Register();
            }
            else if (choice.ToLower() == "x")
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Thanks for using the program!\nAuthors: Valdepenas, Baguyo, Reyes, Olaes");
                Console.ForegroundColor = ConsoleColor.White;
                Environment.Exit(0);
            }
            else
            {
                //do a try except
                Console.WriteLine("Invalid choice. Please try again.");
                new SISProc(); // Restart the process for valid input
            }
        }

        void Login()
        { //STUDENT LOGIN
            Console.Clear();
            Console.WriteLine("LOGIN PAGE \nAre you a student or a teacher? \n1:Student\n2:Teacher\nX:Exit");
            string choice = Convert.ToString(Console.ReadLine());
            if (choice == "1") //Student Login
            {
                Console.Clear();
                Console.WriteLine("LOGIN");

                Console.Write("Please Enter Your Username: ");
                string Username = Console.ReadLine();

                Console.Write("Please Enter Your Password: ");
                string Password = Console.ReadLine();

                // Search StudentStore
                for (int i = 0; i < StudentStore.Count(); i++)
                {
                    Students student = StudentStore.Get(i);

                    if (student.Username.ToLower() == Username.ToLower() &&
                        student.Password == Password)
                    {
                        CurrentLoginID = student.StudentId.ToString();

                        Console.Clear();
                        Console.WriteLine($"Welcome {student.LastName}, {student.FirstName}!");


                        Dashboard dashboard = new Dashboard();
                        dashboard.StudentDashboard(student);
                        return;
                    }
                }

                // No matching student account
                Console.WriteLine("\nInvalid username or password.");
                Console.WriteLine("Press any key to return...");
                Console.ReadKey();

                Login();
            }
            else if (choice == "2") //Teacher Login
            {
                Console.Clear();
                Console.WriteLine("LOGIN");

                Console.Write("Please Enter Your Username: ");
                string Username = Console.ReadLine();

                Console.Write("Please Enter Your Password: ");
                string Password = Console.ReadLine();

                // Search TeacherStore
                for (int i = 0; i < TeacherStore.Count(); i++)
                {
                    Teachers teacher = TeacherStore.Get(i);

                    if (teacher.Username.ToLower() == Username.ToLower() &&
                        teacher.Password.ToLower() == Password.ToLower())
                    {
                        CurrentLoginID = teacher.teacherId.ToString();

                        Console.Clear();
                        Console.WriteLine($"Welcome {teacher.LastName}, {teacher.FirstName}!");

                        Dashboard dashboard = new Dashboard();
                        dashboard.TeacherDashboard(teacher);
                        return;
                    }
                }

                // No matching student account
                Console.WriteLine("\nInvalid username or password.");
                Console.WriteLine("Press any key to return...");
                Console.ReadKey();

                Login();

            }
            else if (choice.ToLower() == "x")
            {
                Console.Clear();
                new SISProc();
            }
            else
            {
                Console.WriteLine("Invalid choice. Please try again.");
                Login(); // Call Login again for valid input)
            }
        }

        void Register()
        {
            Console.WriteLine("REGISTRATION\nWhat are you registering as? \n1:Student\n2:Teacher\nx:Back");
            Console.Write("\nChoice: ");
            
            string choice = Console.ReadLine();
            
            Console.Clear();

            if (choice == "1")
            {
                Console.WriteLine("STUDENT REGISTRATION\nPlease input the following information.");
                // Implement student registration logic here
                Console.Write("\nUsername: ");
                string User = Console.ReadLine();
                Console.Write("Password: ");
                string Pass = Console.ReadLine();
                Console.Write("First Name: ");
                string First = Console.ReadLine();
                Console.Write("Last Name: ");
                string Last = Console.ReadLine();

                int StudentID = 1250 + StudentStore.Count() + 1;
                Students student = new Students(User, Pass, StudentID, First, Last);
                StudentStore.Add(student);

                Console.WriteLine("Registered! Click Enter to Log In.");
                Console.ReadKey();
                Console.Clear();
                Login();

            }
            else if (choice == "2")
            {
                Console.Write("TEACHER REGISTRATION\nPlease input the code to begin: ");
                if (Console.ReadLine() == "1234")
                {
                    Console.WriteLine("Please input the following information.");
                    Console.Write("\nUsername: ");
                    string User = Console.ReadLine();
                    Console.Write("Password: ");
                    string Pass = Console.ReadLine();
                    Console.Write("First Name: ");
                    string First = Console.ReadLine();
                    Console.Write("Last Name: ");
                    string Last = Console.ReadLine();
                    int TeacherID = 1000 + TeacherStore.Count() + 1;

                    Teachers teacher = new Teachers(User, Pass, TeacherID, First, Last);
                    TeacherStore.Add(teacher);
                    
                    Console.WriteLine("Registered! Click Enter to Log In.");
                    Console.ReadKey();
                    Console.Clear();
                    Login();
                }
                else
                {
                    Console.WriteLine("Invalid code. Registration failed.");
                    Register(); // Call Register again for valid input
                }
            }
            else if (choice.ToLower() == "x")
            {
                new SISProc();
            }
            else
            {
                Console.WriteLine("Invalid choice. Please try again.");
                Register(); // Call Register again for valid input
            }
        }


        /*
         API RELATED STUFF
        Similar to REST API, we have the following:
        GET - that retrieves information
        POST - posts new info to store
        PUT - updates an existing item
        PATCH - Modify
        DELETE - Removes a resource

        This allows us to easily manipulate the data store of ALL items (student, teacher, and course) to better accomodate other classes
        also hopefully increases readability in a way
         */

        //GET - gets ALL current items within the store
        public ListArrayADT<Students> RetrieveStudentData()
        {
            return StudentStore;
        }

        public ListArrayADT<Teachers> RetrieveTeacherData()
        {
            return TeacherStore;
        }

        public ListArrayADT<Course> RetrieveCourseData()
        {
            return CourseOfferings;
        }

        //POST - returns true if item was updated, otherwise returns false

        public bool AddStudentInfo(Students item)
        {
            try
            {
                StudentStore.Add(item);
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
            }
            return false;

        }

        public bool AddTeacherInfo(Teachers item)
        {
            try
            {
                TeacherStore.Add(item);
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
            }
            return false;
        }

        public bool AddCourseInfo(Course item)
        {
            try
            {
                CourseOfferings.Add(item);
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
            }
            return false;
        }

        /*
         TODO (finish later): status-code workaround for the API methods
         - Swap the bool returns (POST/PUT/DELETE) for status codes so callers know WHY something failed,
           e.g. an enum or int modeled after HTTP:
             200 OK, 201 Created, 400 Bad Request (invalid input), 404 Not Found (ID not in store),
             409 Conflict (duplicate username/course code), 507 Store Full (ListArrayADT capacity hit), 500 Error (exception)
         - Finish PUT (EditStudentInfo / EditTeacherInfo / EditCourseInfo): find by ID, replace, return 200 or 404.
         - Use these codes in Dashboard's teacher "Editting" option (currently prints "FIX THIS ASAP")
           to show the right message instead of the generic catch block.
        */

        //PUT - returns true if an item is updated, otherwise it remains false
        //public bool EditStudentInfo(Students item)
        //{
        //    StudentStore.
        //}
    }
}
