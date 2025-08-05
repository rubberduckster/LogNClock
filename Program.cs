using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool isRunning = true;
            bool isLoggedIn = false;
            do
            {
                

                Console.WriteLine("0. Exit program");
                if (isLoggedIn == false)
                {
                    Console.WriteLine("1. Login");
                }
                if (isLoggedIn == true)
                {
                    Console.WriteLine("1. Logout");
                }
                Console.WriteLine("2. World time\n");
                Console.Write("Input: ");
                string input = Console.ReadLine();

                switch (input)
                {
                    case "0":
                        isRunning = false;
                        break;
                    case "1":
                        Login();
                        break;
                    case "2":
                        WorldTime();
                        break;
                    default:
                        Console.WriteLine("Invalid input");
                        break;
                }
            } while (isRunning);

            void Login()
            {
                string username = "ruby";
                string password = "123";

                if (isLoggedIn == false)
                {
                    do
                    {
                        Console.Write("Input your username: ");
                        username = Console.ReadLine();

                        if (username != "ruby")
                        {
                            Console.WriteLine("Access denied, try again");
                        }

                    } while (username != "ruby");

                    do
                    {
                        Console.Write("Input your passcode: ");
                        password = Console.ReadLine();


                        if (password != "123")
                        {
                            Console.WriteLine("Access denied, try again");
                        }
                    } while (password != "123");

                    Console.WriteLine("You're logged in.\n");
                    isLoggedIn = true;
                }

                else
                {
                    Console.WriteLine("You're now logged out.\n");
                    isLoggedIn = false;
                }
            }

            static void WorldTime()
            {
                DateTime date = DateTime.Now;
                DateTime value = date.ToLocalTime();

                DateTime utcNow = DateTime.UtcNow;
                TimeZoneInfo easternZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
                DateTime newYorkTime = TimeZoneInfo.ConvertTimeFromUtc(utcNow, easternZone);

                Console.WriteLine("Your current local time is: {0}\n", value);
                Console.WriteLine("Other times:");
                Console.WriteLine("New York: " + newYorkTime.ToString("yyyy/MM/dd HH:mm:ss\n"));
            }
        }
    }
}
