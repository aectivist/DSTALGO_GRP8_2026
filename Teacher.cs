using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject_DSTALGO
{
    internal class Teachers
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public int teacherId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public Teachers(string User, string Pass, int ID, string First, string Last)
        {
            Username = User;
            Password = Pass;
            teacherId = ID;
            FirstName = First;
            LastName = Last;
        }
        public void Output()
        {
            Console.WriteLine($"\nStudent ID: {this.teacherId}");
            Console.WriteLine($"Name: {this.FirstName} {this.LastName}");
            Console.WriteLine($"Username: {this.Username}");
            Console.WriteLine("Press any key...");
            SISProc SIS = new SISProc();
        }
    }

}
