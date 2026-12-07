
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace FinalProject_DSTALGO
{
    internal class Students
    {
        private static readonly Dictionary<int, string> BenildeCourses = new()
    {
        { 1, "AB-CIM" }, { 2, "BPA-D" }, { 3, "BFA-CBA" }, { 4, "BAMP" },
        { 5, "AB-PRD" }, { 6, "AB-THA" }, { 7, "ABANI" }, { 8, "ABFILM" },
        { 9, "ABMMA" }, { 10, "ABPHOTO" }, { 11, "BS-ARCH" }, { 12, "AB-FDM" },
        { 13, "BS-IND" }, { 14, "BS-ID" }, { 15, "BTD" }, { 16, "BS-CAM" },
        { 17, "BS-HLM" }, { 18, "BS-IHM" }, { 19, "BSTM" }, { 20, "BSBA-BM" },
        { 21, "BSBA-EGBM" }, { 22, "BSBA-HRM" }, { 23, "BSBA-MM" }, { 24, "BS-REM" },
        { 25, "BS-SIE" }, { 26, "BSBA-BIA" }, { 27, "BSBA-BSAA" }, { 28, "BS-CSEC" },
        { 29, "BS-IS" }, { 30, "BS-GDD" }, { 31, "AB-DIA" }, { 32, "AB-GPA" },
        { 33, "BAPDST" }, { 34, "BSLI" }, { 35, "B-HOLD" }, { 36, "AIA" }
    };

        public string Username { get; private set; }
        public string Password { get; private set; }
        public int StudentId { get; private set; }
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public string Course { get; private set; }
        
        public double Balance { get; set; } = 0;
        public string[] Classes { get; set; }

        public Students(string User, string Pass, int ID, string First, string Last)
        {
            Username = User;
            Password = Pass;
            StudentId = ID;
            FirstName = First;
            LastName = Last;
            CourseSelect();
        }

        public void CourseSelect()
        {
            Console.WriteLine("LIST OF COURSES");
            foreach (var (index, code) in BenildeCourses)
            {
                Console.WriteLine($"{index}: {code}");
            }

            while (true)
            {
                Console.Write("Selected Course (enter number): ");
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int selectedIndex) &&
                    BenildeCourses.TryGetValue(selectedIndex, out string? courseCode))
                {
                    Course = courseCode;
                    Console.WriteLine($"Course updated to: {Course}");
                    break;
                }

                Console.WriteLine("Invalid selection. Please enter a valid course number.");
                Console.ReadKey();
                Console.Clear();
                CourseSelect();
            }
        }

        public void Output()
        {
            Console.WriteLine($"\nStudent ID: {this.StudentId}");
            Console.WriteLine($"Name: {this.FirstName} {this.LastName}");
            Console.WriteLine($"Username: {this.Username}");
            Console.WriteLine($"Course: {this.Course}");
            Console.WriteLine($"Outstanding Balance: {this.Balance}");
            Console.WriteLine("Press any key...");
        }
    }
}
