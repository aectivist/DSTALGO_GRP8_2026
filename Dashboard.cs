using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Reflection.Metadata.BlobBuilder;
using static FinalProject_DSTALGO.SISProc;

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


        private readonly SISProc SIS;
        public Dashboard(SISProc sis)
        {
            SIS = sis;
        }
        public void StudentDashboard(Students student)
        {
            while (true)
            {
                ColorWriteLine("\nPress any key to continue...", 7);
                Console.ReadKey();
                Console.Clear();

                ColorWriteLine($"Hello {student.LastName}, {student.FirstName}!", 3);
                ColorWriteLine("STUDENT DASHBOARD", 3);
                Console.WriteLine("1: View Profile");
                Console.WriteLine("2: Course Offerings");
                Console.WriteLine("3: Balance");
                Console.WriteLine("4: Current Schedule");
                ColorWriteLine("\nX: Logout", 4);

                Console.Write("\nChoice: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    student.Output();
                }
                else if (choice == "2")
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write("What would you like to do? \n1: View Course Offerings\n2: Enroll in a Course\n3: Drop a Course\nChoice: ");
                    Console.ForegroundColor = ConsoleColor.White;
                    string decision = Console.ReadLine();
                    if (decision == "1")
                    {
                        ListArrayADT<Course> ListOfCourses = SIS.RetrieveCourseData();
                        if (ListOfCourses.IsEmpty())
                        {
                            ColorWriteLine("No courses are being offered yet.", 6);
                        }
                        for (int i = 0; i < ListOfCourses.Count(); i++)
                        {
                            Course Classes = ListOfCourses.Get(i);
                            if (Classes != null)
                            {
                                DisplayCourse(Classes);
                            }
                        }
                    }
                    else if (decision == "2")
                    {
                        Console.Write("Please provide a Course Code to Enroll: ");
                        string courseCodeToEnroll = Console.ReadLine();
                        Course? FoundCourse = SIS.RetrieveCourseBasedOnCode(courseCodeToEnroll);

                        if (FoundCourse == null)
                        {
                            ColorWriteLine("Course not found! Please try again.", 4);
                        }
                        else if (FoundCourse.HasStudent(student))
                        {
                            ColorWriteLine("You're already pending or enrolled in this course.", 6);
                        }
                        else if (HasScheduleConflict(student, FoundCourse))
                        {
                            ColorWriteLine("You already have a course at that schedule. Please choose a different course.", 4);
                        }
                        else if (FoundCourse.IsFull())
                        {
                            ColorWriteLine("Failed to enroll. The course is full.", 4);
                        }
                        else
                        {
                            FoundCourse.EnrollStudent(student);
                            ColorWriteLine("Successfully enrolled in the course! Please wait for approval from teacher.", 2);
                        }
                    }
                    else if (decision == "3")
                    {
                        Console.Write("Please provide a Course Code to Drop: ");
                        string courseCodeToDrop = Console.ReadLine();
                        Course? FoundCourse = SIS.RetrieveCourseBasedOnCode(courseCodeToDrop);

                        if (FoundCourse == null)
                        {
                            ColorWriteLine("Course not found! Please try again.", 4);
                        }
                        else if (FoundCourse.DropStudent(student))
                        {
                            ColorWriteLine("Successfully dropped the course!", 2);
                        }
                        else
                        {
                            ColorWriteLine("You're not enrolled in this course.", 6);
                        }
                    }
                    else
                    {
                        ColorWriteLine("Invalid choice. Please try again.", 4);
                    }
                }
                else if (choice == "3")
                {
                    ColorWriteLine($"Current Balance: {student.Balance}", 6);
                }
                else if (choice == "4")
                {
                    ColorWriteLine("\nCurrent Schedule:\n", 3);
                    bool HasCourses = false;
                    ListArrayADT<Course> ListOfCourses = SIS.RetrieveCourseData();
                    for (int i = 0; i < ListOfCourses.Count(); i++)
                    {
                        Course Classes = ListOfCourses.Get(i);
                        if (Classes != null && Classes.HasStudent(student))
                        {
                            if (Classes.AcceptedStudents.Find(student) != -1)
                            {
                                ColorWriteLine("Status: Accepted", 2);
                            }
                            else
                            {
                                ColorWriteLine("Status: Pending", 6);
                            }
                            DisplayCourse(Classes);
                            HasCourses = true;
                        }
                    }
                    if (!HasCourses)
                    {
                        ColorWriteLine("You're not enrolled in any courses yet.", 6);
                    }
                }
                else if (choice.ToLower() == "x")
                {
                    Console.Clear();
                    return;
                }
                else
                {
                    ColorWriteLine("Invalid choice. Please try again.", 4);
                }
            }
        }

        public void TeacherDashboard(Teachers teacher)
        {
            while (true)
            {
                ListArrayADT<Course> TeacherCourse = new ListArrayADT<Course>(10); //can have a maximum of TEN courses per teacher
                TeacherCourseRetrieval(teacher, TeacherCourse); //retrieve all the teacher's courses

                ColorWriteLine("\nPress any key to continue...", 7);
                Console.ReadKey();
                Console.Clear();

                ColorWriteLine($"Hello {teacher.LastName}, {teacher.FirstName}!", 3);
                ColorWriteLine("TEACHER DASHBOARD", 3);
                Console.WriteLine("1: View Profile");
                Console.WriteLine("2: Class/Enrollment Details");
                Console.WriteLine("3: Student Management");
                ColorWriteLine("\nX: Logout", 4);

                Console.Write("\nChoice: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    ColorWriteLine($"\nTeacher ID: {teacher.teacherId}", 3);
                    Console.WriteLine($"Name: {teacher.FirstName} {teacher.LastName}");
                    Console.WriteLine($"Username: {teacher.Username}");
                }
                else if (choice == "2")
                {
                    try
                    {
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("CLASS/ENROLLMENT DETAILS PAGE\n1: View Current Courses\n2: Create a Course\n3: Edit a Course\n4: Delete a Course\nChoice: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        string decision = Console.ReadLine();
                        if (decision == "1") // VIEW COURSE
                        {
                            ColorWriteLine("\nCurrent Courses:\n", 3);
                            if (TeacherCourse.IsEmpty())
                            {
                                ColorWriteLine("You don't have any courses yet.", 6);
                            }
                            for (int i = 0; i < TeacherCourse.Count(); i++)
                            {
                                Course Classes = TeacherCourse.Get(i);
                                if (Classes != null)
                                {
                                    DisplayCourse(Classes);
                                }
                            }
                        }
                        else if (decision == "2") // ADD COURSE
                        {
                            if (TeacherCourse.IsFull())
                            {
                                ColorWriteLine("You've reached the maximum of 10 courses. Please delete a course first.", 6);
                            }
                            else
                            {
                                Console.Write("Enter Course Code: ");
                                string Code = Console.ReadLine();

                                if (SIS.RetrieveCourseBasedOnCode(Code) != null)
                                {
                                    ColorWriteLine("That Course Code already exists! Please use a different one.", 4);
                                }
                                else
                                {
                                    Console.Write("\nEnter Course Name: ");
                                    string Name = Console.ReadLine();
                                    Console.Write("\nEnter Course Room: ");
                                    string Room = Console.ReadLine();
                                    Console.Write("\nEnter Course Units: ");
                                    int Units = int.Parse(Console.ReadLine());
                                    Console.Write("\nEnter Maximum Slots: ");
                                    int Slots = int.Parse(Console.ReadLine());
                                    Console.Write("\nDays: Saturday, Sunday, Monday, Tuesday, Wednesday, Thursday, Friday\nEnter Course Schedule (Day HH:MM): ");
                                    string ScheduleCourse = ReadSchedule();

                                    if (ScheduleCourse == null)
                                    {
                                        ColorWriteLine("Invalid schedule. Please enter a day and time like Monday 09:00.", 4);
                                    }
                                    else if (Units <= 0 || Slots <= 0)
                                    {
                                        ColorWriteLine("Units and Maximum Slots must be more than 0. Please try again.", 4);
                                    }
                                    else
                                    {
                                        Course course = new Course(teacher.teacherId, Code, Name, Room, Units, Slots, ScheduleCourse);
                                        if (SIS.AddCourseInfo(course))
                                        {
                                            ColorWriteLine("Course added successfully!", 2);
                                        }
                                        else
                                        {
                                            ColorWriteLine("Failed to add course. Something wrong happened in the backend. Please contact a developer immediately.", 4);
                                        }
                                    }
                                }
                            }
                        }
                        else if (decision == "3") // EDIT COURSE
                        {
                            Console.Write("Please Provide a Course Code to Edit: ");
                            string courseCodeToEdit = Console.ReadLine();
                            Course? Classes = FindTeacherCourse(TeacherCourse, courseCodeToEdit);

                            if (Classes == null)
                            {
                                ColorWriteLine("Course not found in your courses! Please try again.", 4);
                            }
                            else
                            {
                                Console.Write("Enter Course Name: ");
                                string Name = Console.ReadLine();
                                Console.Write("Enter Course Room: ");
                                string Room = Console.ReadLine();
                                Console.Write("Enter Course Units: ");
                                int Units = int.Parse(Console.ReadLine());
                                Console.Write("Enter Maximum Slots: ");
                                int Slots = int.Parse(Console.ReadLine());
                                Console.Write("Days: Saturday, Sunday, Monday, Tuesday, Wednesday, Thursday, Friday\nEnter Course Schedule (Day HH:MM): ");
                                string ScheduleCourse = ReadSchedule();

                                if (ScheduleCourse == null)
                                {
                                    ColorWriteLine("Invalid schedule. Please enter a day and time like Monday 09:00.", 4);
                                }
                                else if (Units <= 0 || Slots <= 0)
                                {
                                    ColorWriteLine("Units and Maximum Slots must be more than 0. Please try again.", 4);
                                }
                                else if (Slots < Classes.AcceptedStudents.Count())
                                {
                                    ColorWriteLine($"Maximum Slots can't be lower than the {Classes.AcceptedStudents.Count()} students already accepted.", 4);
                                }
                                else
                                {
                                    int OldUnits = Classes.Units;
                                    Course updatedCourse = new Course(teacher.teacherId, Classes.CourseCode, Name, Room, Units, Slots, ScheduleCourse);
                                    if (SIS.EditCourseInfo(updatedCourse))
                                    {
                                        for (int i = 0; i < Classes.AcceptedStudents.Count(); i++)
                                        {
                                            Students kid = Classes.AcceptedStudents.Get(i);
                                            kid.Balance += (Units - OldUnits) * Course.FeePerUnit;
                                        }
                                        ColorWriteLine("Course updated successfully!", 2);
                                    }
                                    else
                                    {
                                        ColorWriteLine("Failed to update course. Something wrong happened in the backend. Please contact a developer immediately.", 4);
                                    }
                                }
                            }
                        }
                        else if (decision == "4") //DELETE COURSE
                        {
                            Console.Write("Please provide a Course Code to Delete: ");
                            string courseCodeToDelete = Console.ReadLine();
                            Course? Classes = FindTeacherCourse(TeacherCourse, courseCodeToDelete);

                            if (Classes == null)
                            {
                                ColorWriteLine("Course not found in your courses! Please try again.", 4);
                            }
                            else if (SIS.DeleteCourseInfo(Classes.CourseCode))
                            {
                                for (int i = 0; i < Classes.AcceptedStudents.Count(); i++)
                                {
                                    Students kid = Classes.AcceptedStudents.Get(i);
                                    kid.Balance -= Classes.Units * Course.FeePerUnit;
                                }
                                ColorWriteLine("Course deleted successfully!", 2);
                            }
                            else
                            {
                                ColorWriteLine("Failed to delete course. Something wrong happened in the backend. Please contact a developer immediately.", 4);
                            }
                        }
                        else
                        {
                            ColorWriteLine("Invalid choice. Please try again.", 4);
                        }

                    }
                    catch (Exception e)
                    {
                        Console.Clear();
                        ColorWriteLine($"Error: {e.Message}", 4);
                        ColorWriteLine("Please try again in a few.", 4);
                    }
                }
                else if (choice == "3")
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write("STUDENT MANAGEMENT\n1: View Pending Students\n2: Approve/Reject Students\n3: View Accepted Students\nChoice: ");
                    Console.ForegroundColor = ConsoleColor.White;
                    string UserInput = Console.ReadLine();

                    if (UserInput != "1" && UserInput != "2" && UserInput != "3")
                    {
                        ColorWriteLine("Invalid choice. Please try again.", 4);
                    }
                    else
                    {
                        Console.Write("Please Input Your Course Code: ");
                        string CourseCode = Console.ReadLine();
                        Course? FoundCourse = FindTeacherCourse(TeacherCourse, CourseCode);

                        if (FoundCourse == null)
                        {
                            ColorWriteLine("Course not found in your courses! Please try again.", 4);
                        }
                        else if (UserInput == "1")
                        {
                            if (FoundCourse.PendingStudents.IsEmpty())
                            {
                                ColorWriteLine("No pending students.", 6);
                            }
                            for (int i = 0; i < FoundCourse.PendingStudents.Count(); i++)
                            {
                                Students kid = FoundCourse.PendingStudents.Find(i);
                                kid.Output();
                                ColorWriteLine("---------------------\n", 7);
                            }
                        }
                        else if (UserInput == "2")
                        {
                            while (!FoundCourse.PendingStudents.IsEmpty())
                            {
                                Students CurrentKid = FoundCourse.PendingStudents.Peek();
                                ColorWriteLine("Current Student: ", 3);
                                CurrentKid.Output();
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.Write("\nAccept? Y/N (X to stop): ");
                                Console.ForegroundColor = ConsoleColor.White;
                                string AcceptChoice = Console.ReadLine();

                                if (AcceptChoice.ToLower() == "y")
                                {
                                    if (FoundCourse.IsFull())
                                    {
                                        ColorWriteLine("Can't accept, the course is already full.", 4);
                                    }
                                    else
                                    {
                                        FoundCourse.AcceptStudent(CurrentKid);
                                        FoundCourse.PendingStudents.Dequeue();
                                        ColorWriteLine("Accepted!", 2);
                                    }
                                }
                                else if (AcceptChoice.ToLower() == "n")
                                {
                                    FoundCourse.PendingStudents.Dequeue();
                                    ColorWriteLine("Rejected.", 4);
                                }
                                else if (AcceptChoice.ToLower() == "x")
                                {
                                    break;
                                }
                                else
                                {
                                    ColorWriteLine("Error, invalid input. Please try again.", 4);
                                }
                            }

                            if (FoundCourse.PendingStudents.IsEmpty())
                            {
                                ColorWriteLine("No pending students to approve.", 6);
                            }
                        }
                        else if (UserInput == "3")
                        {
                            if (FoundCourse.AcceptedStudents.IsEmpty())
                            {
                                ColorWriteLine("No accepted students yet.", 6);
                            }
                            for (int i = 0; i < FoundCourse.AcceptedStudents.Count(); i++)
                            {
                                Students kid = FoundCourse.AcceptedStudents.Get(i);
                                kid.Output();
                                ColorWriteLine("---------------------\n", 7);
                            }
                        }
                    }
                }
                else if (choice.ToLower() == "x")
                {
                    Console.Clear();
                    return;
                }
                else
                {
                    ColorWriteLine("Invalid choice. Please try again.", 4);
                }
            }
        }

        void TeacherCourseRetrieval(Teachers teacher, ListArrayADT<Course> TeacherCourse)
        {
            ListArrayADT<Course> ListOfCourses = SIS.RetrieveCourseData();
            for (int i = 0; i < ListOfCourses.Count(); i++)
            {
                Course Classes = ListOfCourses.Get(i);
                if (Classes != null && Classes.TeacherID == teacher.teacherId && !TeacherCourse.IsFull())
                {
                    TeacherCourse.Add(Classes);
                }
            }
        }

        Course? FindTeacherCourse(ListArrayADT<Course> TeacherCourse, string CourseCode)
        {
            for (int i = 0; i < TeacherCourse.Count(); i++)
            {
                Course Classes = TeacherCourse.Get(i);
                if (Classes != null && Classes.CourseCode.ToLower() == CourseCode.ToLower())
                {
                    return Classes;
                }
            }
            return null;
        }

        bool HasScheduleConflict(Students student, Course NewCourse)
        {
            ListArrayADT<Course> ListOfCourses = SIS.RetrieveCourseData();
            for (int i = 0; i < ListOfCourses.Count(); i++)
            {
                Course Classes = ListOfCourses.Get(i);
                if (Classes != null && Classes != NewCourse && Classes.HasStudent(student) && Classes.Schedule == NewCourse.Schedule)
                {
                    return true;
                }
            }
            return false;
        }

        string? ReadSchedule()
        {
            string[] Days = { "Saturday", "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday" };
            string[] Parts = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (Parts.Length != 2)
            {
                return null;
            }
            for (int i = 0; i < Days.Length; i++)
            {
                if (Days[i].ToLower() == Parts[0].ToLower() && DateTime.TryParse(Parts[1], out DateTime Time))
                {
                    return $"{Days[i]} {Time.ToString("HH:mm")}";
                }
            }
            return null;
        }

        void DisplayCourse(Course Classes)
        {
            ColorWriteLine($"Course Code: {Classes.CourseCode}", 3);
            Console.WriteLine($"Course Name: {Classes.CourseName}");
            Console.WriteLine($"Course Room: {Classes.CourseRoom}");
            Console.WriteLine($"Course Units: {Classes.Units}");
            Console.WriteLine($"Slots Taken: {Classes.AcceptedStudents.Count()}/{Classes.MaxSlots}");
            Console.WriteLine($"Course Schedule: {Classes.Schedule}");
            ColorWriteLine("-----------------------------", 7);
        }

    }
}
