using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FloatingCityChallenge
{
    public static class Message
    {
        public static void ShowWelcome()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("======================================");
            Console.WriteLine("     FLOATING CITY CHALLENGE");
            Console.WriteLine("======================================");

            Console.ResetColor();

            Console.WriteLine("Build your futuristic floating city!");
        }

        public static void ShowMainMenu()
        {
            Console.WriteLine();
            Console.WriteLine("========== MAIN MENU ==========");
            Console.WriteLine("1. Show City Status");
            Console.WriteLine("2. Construct a Building");
            Console.WriteLine("3. Generate Energy");
            Console.WriteLine("4. Upgrade a Building");
            Console.WriteLine("5. Show All Buildings");
            Console.WriteLine("6. Save Game");
            Console.WriteLine("7. Load Game");
            Console.WriteLine("8. Quit");
            Console.WriteLine("===============================");
            Console.Write("Select an option: ");
        }

        public static void ShowSuccess(string message)
        {
            ConsoleColor previous = Console.ForegroundColor;

            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("[SUCCESS] " + message);

            Console.ForegroundColor = previous;
        }

        public static void ShowError(string message)
        {
            ConsoleColor previous = Console.ForegroundColor;

            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("[ERROR] " + message);

            Console.ForegroundColor = previous;
        }

        public static void ShowCityStatus()
        {
            City city = City.GetInstance();

            Console.WriteLine();
            Console.WriteLine("========== CITY STATUS ==========");

            Console.WriteLine("City Name: " + city.Name);
            Console.WriteLine("Energy Credits: " + city.EnergyCredits);
            Console.WriteLine("Development Points: " + city.DevelopmentPoints);
            Console.WriteLine("Current Tier: " + city.CurrentTier);
            Console.WriteLine("Building Count: " + city.Buildings.Count);

            Console.WriteLine("=================================");
        }
    }
}
