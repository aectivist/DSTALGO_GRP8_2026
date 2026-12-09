namespace FinalProject_DSTALGO
{
    internal class Program
    {
        static void Main(string[] args)
        { 
            //Underlying API
            new SISProc();

            /*
             NOTE FOR PROGRAMMER (me, IN CASE YOU FORGET!):
            the code is very simple. It is arranged into a few different ways:
            think of SISProc as the MAIN Program/API. It consolidates all different types of processes into one.

            SISADT is the customized ADT built for our program. It is what allows us to hold various items into the program.

            Student, Teacher, Course - these are the classes that allow us to format our data according to specified requirements.

            Dashboard - our main class for holding student and teacher dashboard. My aim was to implement this in a seperate class because SISProc got too heavy.

            5 different classes, each with their own different purpose. This allows Main() to ultimately be free, allowing anyone to add their other classes/programs into main.

            ANOTHER THING TO NOTE, each login utilizes not sessions, but passes the entire user info as an argument to the next function (dashboard)

            May be bad practice, Idek. I may be in the wrong here either, but again this is just me winging it atp :p - az
             */
        }
    }
}
