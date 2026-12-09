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

        //Student's Store
        public ListArrayADT<Students> StudentStore = new ListArrayADT<Students>(100);

        //Teacher's Store
        public ListArrayADT<Teachers> TeacherStore = new ListArrayADT<Teachers>(100);

        //Course Offerings Store
        public ListArrayADT<Course> CourseOfferings = new ListArrayADT<Course>(100);
        private int triplechecks = 0;

        

        public SISProc() {
            while (true){
                Console.Clear();//in case the first didn't work

                Console.WriteLine("\u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m      \u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██\u001b[0;34m   \u001b[0;37m \u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██████\u001b[0m\n\u001b[0;34m▐\u001b[0;94m██\u001b[0;34m    \u001b[0;37m \u001b[0;34m▐\u001b[0;94m██\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██\u001b[0;34m    \u001b[0;37m      \u001b[0;34m▐\u001b[0;94m██ \u001b[0;34m▐\u001b[0;94m██\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██\u001b[0;34m    \u001b[0;37m \u001b[0;94m  \u001b[0;34m▐\u001b[0;94m██\u001b[0;34m  \u001b[0;37m \u001b[0;34m▐\u001b[0;94m██ \u001b[0;34m▐\u001b[0;94m██\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██\u001b[0;34m   \u001b[0;37m \u001b[0;34m▐\u001b[0;94m██\u001b[0;34m    \u001b[0;37m \u001b[0;34m▐\u001b[0;94m██ \u001b[0;34m▐\u001b[0;94m██\u001b[0m\n\u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m      \u001b[0;34m▐\u001b[0;94m██  \u001b[0;34m▐\u001b[0;94m█\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m \u001b[0;94m  \u001b[0;34m▐\u001b[0;94m██\u001b[0;34m  \u001b[0;37m \u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██\u001b[0;34m   \u001b[0;37m \u001b[0;34m▐\u001b[0;94m██ \u001b[0;34m▐\u001b[0;94m██\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██ \u001b[0;34m▐\u001b[0;94m██\u001b[0m\n\u001b[0;94m    \u001b[0;34m▐\u001b[0;94m██\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██\u001b[0;37m \u001b[0;94m    \u001b[0;34m▐\u001b[0;94m██\u001b[0;37m      \u001b[0;34m▐\u001b[0;94m██ \u001b[0;34m▐\u001b[0;94m██\u001b[0;37m \u001b[0;94m    \u001b[0;34m▐\u001b[0;94m██\u001b[0;37m \u001b[0;94m  \u001b[0;34m▐\u001b[0;94m██\u001b[0;34m  \u001b[0;37m \u001b[0;34m▐\u001b[0;94m██ \u001b[0;34m▐\u001b[0;94m██\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██\u001b[0;34m   \u001b[0;37m \u001b[0;34m▐\u001b[0;94m██  \u001b[0;34m▐\u001b[0;94m█\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██ \u001b[0;34m▐\u001b[0;94m██\u001b[0m\n\u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m      \u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m \u001b[0;94m  \u001b[0;34m▐\u001b[0;94m██\u001b[0;34m  \u001b[0;37m \u001b[0;34m▐\u001b[0;94m██ \u001b[0;34m▐\u001b[0;94m██\u001b[0;37m \u001b[0;34m▐\u001b[0;94m█████\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██████\u001b[0;37m \u001b[0;34m▐\u001b[0;94m██████\u001b[0m");
                ColorWriteLine("Authors: Valdepenas, Baguyo, Reyes, Olaes", 8);//place your names here
                Console.Write("\nWelcome to the Student Information System\nPlease select an option:\n1: Login\n2: Register\nx: Exit\nChoice: ");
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
                    ColorWriteLine("Thanks for using the program!\nAuthors: Valdepenas, Baguyo, Reyes, Olaes", 1);
                    Environment.Exit(0);
                }
                else
                {
                    //do a try except
                    ColorWriteLine("Invalid choice. Please try again.", 4);
                    ColorWriteLine("Press any key to return...", 7);
                    Console.ReadKey();
                    // Restart the process for valid input
                }
            }
        }

        void Login()
        { //STUDENT LOGIN
            Console.Clear();
            ColorWriteLine("LOGIN PAGE \nAre you a student or a teacher? \n1:Student\n2:Teacher\nX:Back", 3);
            string choice = Convert.ToString(Console.ReadLine());
            if (choice == "1") //Student Login
            {
                Console.Clear();
                ColorWriteLine("LOGIN", 3);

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

                        Console.Clear();
                        ColorWriteLine($"Welcome {student.LastName}, {student.FirstName}!", 2);


                        Dashboard dashboard = new Dashboard(this);
                        dashboard.StudentDashboard(student);
                        return;
                    }
                }

                // No matching student account
                if (triplechecks <= 3)
                {
                    triplechecks++;
                    ColorWriteLine("\nInvalid username or password.", 4);
                    ColorWriteLine("Press any key to return...", 7);
                    Console.ReadKey();
                }else
                {
                    ColorWriteLine("Session burned. Please reset the program again.", 4);
                    ColorWriteLine("Press any key to return...", 7);
                    Console.ReadKey();
                    Environment.Exit(0);
                }


                    Login();
            }
            else if (choice == "2") //Teacher Login
            {
                Console.Clear();
                ColorWriteLine("LOGIN", 3);

                Console.Write("Please Enter Your Username: ");
                string Username = Console.ReadLine();

                Console.Write("Please Enter Your Password: ");
                string Password = Console.ReadLine();

                // Search TeacherStore
                for (int i = 0; i < TeacherStore.Count(); i++)
                {
                    Teachers teacher = TeacherStore.Get(i);

                    if (teacher.Username.ToLower() == Username.ToLower() &&
                        teacher.Password == Password)
                    {

                        Console.Clear();
                        ColorWriteLine($"Welcome {teacher.LastName}, {teacher.FirstName}!", 2);

                        Dashboard dashboard = new Dashboard(this);
                        dashboard.TeacherDashboard(teacher);
                        return;
                    }
                }

                // No matching student account
                ColorWriteLine("\nInvalid username or password.", 4);
                ColorWriteLine("Press any key to return...", 7);
                Console.ReadKey();

                Login();

            }
            else if (choice.ToLower() == "x")
            {
                Console.Clear();
                return;
            }
            else
            {
                ColorWriteLine("Invalid choice. Please try again.", 4);
                ColorWriteLine("Press any key to return...", 7);
                Console.ReadKey();
                Login(); // Call Login again for valid input)
            }
        }

        void Register()
        {
            ColorWriteLine("REGISTRATION\nWhat are you registering as? \n1:Student\n2:Teacher\nx:Back", 3);
            Console.Write("\nChoice: ");
            
            string choice = Console.ReadLine();
            
            Console.Clear();

            if (choice == "1")
            {
                ColorWriteLine("STUDENT REGISTRATION\nPlease input the following information.", 3);
                // Implement student registration logic here
                Console.Write("\nUsername: ");
                string User = Console.ReadLine();
                if (UsernameTaken(User))
                {
                    ColorWriteLine("That username is already taken. Please try a different one.\n", 4);
                    Register();
                    return;
                }
                Console.Write("Password: ");
                string Pass = Console.ReadLine();
                Console.Write("First Name: ");
                string First = Console.ReadLine();
                Console.Write("Last Name: ");
                string Last = Console.ReadLine();

                int StudentID = 1250 + StudentStore.Count() + 1;
                Students student = new Students(User, Pass, StudentID, First, Last);
                StudentStore.Add(student);

                ColorWriteLine("Registered! Click Enter to Log In.", 2);
                Console.ReadKey();
                Console.Clear();
                Login();

            }
            else if (choice == "2")
            {
                ColorWrite("TEACHER REGISTRATION\nPlease input the code to begin: ", 3);
                if (Console.ReadLine() == "1234")
                {
                    Console.WriteLine("Please input the following information.");
                    Console.Write("\nUsername: ");
                    string User = Console.ReadLine();
                    if (UsernameTaken(User))
                    {
                        ColorWriteLine("That username is already taken. Please try a different one.\n", 4);
                        Register();
                        return;
                    }
                    Console.Write("Password: ");
                    string Pass = Console.ReadLine();
                    Console.Write("First Name: ");
                    string First = Console.ReadLine();
                    Console.Write("Last Name: ");
                    string Last = Console.ReadLine();
                    int TeacherID = 1000 + TeacherStore.Count() + 1;

                    Teachers teacher = new Teachers(User, Pass, TeacherID, First, Last);
                    TeacherStore.Add(teacher);
                    
                    ColorWriteLine("Registered! Click Enter to Log In.", 2);
                    Console.ReadKey();
                    Console.Clear();
                    Login();
                }
                else
                {
                    ColorWriteLine("Invalid code. Registration failed.", 4);
                    Register(); // Call Register again for valid input
                }
            }
            else if (choice.ToLower() == "x")
            {
                return;
            }
            else
            {
                ColorWriteLine("Invalid choice. Please try again.", 4);
                Register(); // Call Register again for valid input
            }
        }

        bool UsernameTaken(string User)
        {
            for (int i = 0; i < StudentStore.Count(); i++)
            {
                Students student = StudentStore.Get(i);
                if (student != null && student.Username.ToLower() == User.ToLower())
                {
                    return true;
                }
            }
            for (int i = 0; i < TeacherStore.Count(); i++)
            {
                Teachers teacher = TeacherStore.Get(i);
                if (teacher != null && teacher.Username.ToLower() == User.ToLower())
                {
                    return true;
                }
            }
            return false;
        }

        public static void ColorWriteLine(string text, int color)
        {
            ColorWrite(text, color);
            Console.WriteLine();
        }

        public static void ColorWrite(string text, int color)
        {
            if (color == 1)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
            }
            else if (color == 2)
            {
                Console.ForegroundColor = ConsoleColor.Green;
            }
            else if (color == 3)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
            }
            else if (color == 4)
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }
            else if (color == 5)
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
            }
            else if (color == 6)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
            }
            else if (color == 7)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
            }
            else if (color == 8)
            {
                Console.ForegroundColor = ConsoleColor.DarkCyan;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.White;
            }

            Console.Write(text);
            Console.ForegroundColor = ConsoleColor.White;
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

        public Course? RetrieveCourseBasedOnCode(string CourseCode)
        {
            for (int i = 0; i < CourseOfferings.Count(); i++)
            {
                Course Classes = CourseOfferings.Get(i);
                if (Classes != null && Classes.CourseCode.ToLower() == CourseCode.ToLower())
                {
                    return Classes;
                }
            }
            return null;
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

        //PUT - returns true if item was updated, otherwise returns false
        public bool EditStudentInfo(Students item)
        {
            try
            {
                for (int i = 0; i < StudentStore.Count(); i++)
                {
                    Students ListOfStudents = StudentStore.Get(i);
                    if (ListOfStudents != null && ListOfStudents.StudentId == item.StudentId)
                    {
                        StudentStore.Set(i, item);
                        return true;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
            }
            return false;

        }

        public bool EditTeacherInfo(Teachers item)
        {
            try
            {
                for (int i = 0; i < TeacherStore.Count(); i++)
                {
                    Teachers ListOfTeachers = TeacherStore.Get(i);
                    if (ListOfTeachers != null && ListOfTeachers.teacherId == item.teacherId)
                    {
                        TeacherStore.Set(i, item);
                        return true;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
            }
            return false;
        }

        public bool EditCourseInfo(Course item)
        {
            try
            {
                for (int i = 0; i < CourseOfferings.Count(); i++)
                {
                    Course Classes = CourseOfferings.Get(i);
                    if (Classes != null && Classes.CourseCode.ToLower() == item.CourseCode.ToLower())
                    {
                        Classes.CourseName = item.CourseName;
                        Classes.CourseRoom = item.CourseRoom;
                        Classes.Units = item.Units;
                        Classes.MaxSlots = item.MaxSlots;
                        Classes.Schedule = item.Schedule;
                        return true;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
            }
            return false;
        }

        //DELETE - returns true if an item is deleted, otherwise it remains false
        public bool DeleteStudentInfo(int studentId)
        {
            try
            {
                for (int i = 0; i < StudentStore.Count(); i++)
                {
                    Students ListOfStudents = StudentStore.Get(i);
                    if (ListOfStudents != null && ListOfStudents.StudentId == studentId)
                    {
                        StudentStore.Remove(i);
                        return true;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
            }
            return false;
        }

        public bool DeleteTeacherInfo(int teacherId)
        {
            try
            {
                for (int i = 0; i < TeacherStore.Count(); i++)
                {
                    Teachers ListOfTeachers = TeacherStore.Get(i);
                    if (ListOfTeachers != null && ListOfTeachers.teacherId == teacherId)
                    {
                        TeacherStore.Remove(i);
                        return true;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
            }
            return false;
        }

        public bool DeleteCourseInfo(string courseCode)
        {
            try
            {
                for (int i = 0; i < CourseOfferings.Count(); i++)
                {
                    Course Classes = CourseOfferings.Get(i);
                    if (Classes != null && Classes.CourseCode.ToLower() == courseCode.ToLower())
                    {
                        CourseOfferings.Remove(i);
                        return true;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
            }
            return false;
        }



        //PUT - returns true if an item is updated, otherwise it remains false
        //public bool EditStudentInfo(Students item)
        //{
        //    StudentStore.
        //}
    }
}
