using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FloatingCityChallenge
{
    class Program
    {
        static void Main(string[] args)
        {
            Message.ShowWelcome();

            Console.WriteLine();
            Console.Write("Enter City Name: ");

            string cityName = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(cityName))
            {
                Message.ShowError(
                    "City name cannot be empty.");

                Console.Write("Enter City Name: ");
                cityName = Console.ReadLine();
            }

            GameManager.StartGame(cityName);

            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);

            ConsoleKeyInfo input;

            do
            {
                Console.Clear();

                Message.ShowCityStatus();

                Message.ShowMainMenu();

                input = Console.ReadKey(true);

                Console.WriteLine(input.KeyChar);

                switch (input.KeyChar)
                {
                    case '1':
                        Message.ShowCityStatus();
                        break;

                    case '2':
                        Console.WriteLine();
                        Console.WriteLine("Choose Building:");
                        Console.WriteLine("1. Solar Station - 50 Credits");
                        Console.WriteLine("2. Sky Garden - 70 Credits");
                        Console.WriteLine("3. Energy Tower - 100 Credits");

                        Console.Write("Enter choice: ");

                        if (int.TryParse(Console.ReadLine(), out int choice))
                        {
                            GameManager.ConstructBuilding(choice);
                        }
                        else
                        {
                            Message.ShowError("Please enter a valid number.");
                        }

                        break;

                    case '3':
                        GameManager.GenerateEnergy();
                        break;

                    case '4':
                        Console.Write("Enter Building ID to upgrade: ");

                        if (int.TryParse(Console.ReadLine(), out int buildingId))
                        {
                            GameManager.UpgradeBuilding(buildingId);
                        }
                        else
                        {
                            Message.ShowError("Invalid Building ID.");
                        }

                        break;

                    case '5':
                        GameManager.ShowAllBuildings();
                        break;

                    case '6':
                        GameManager.SaveGame();
                        break;

                    case '7':
                        GameManager.LoadGame();
                        break;

                    case '8':
                        GameManager.gameQuit = true;

                        Message.ShowSuccess("You have exited the game.");

                        break;

                    default:
                        Message.ShowError("Invalid menu selection. Choose 1-8.");

                        break;
                }

                if (!GameManager.gameOver && !GameManager.gameQuit)
                {
                    Console.WriteLine();
                    Console.WriteLine("Press any key to return to menu...");

                    Console.ReadKey(true);
                }

            }
            while (!GameManager.gameOver &&!GameManager.gameQuit);

            Console.WriteLine();

            if (GameManager.gameOver)
            {
                Console.WriteLine("Game ended: Victory!");
            }
            else if (GameManager.gameQuit)
            {
                Console.WriteLine("Game ended: You chose to quit.");
            }

            Console.WriteLine();
            Console.WriteLine("Thank you for playing!");
        }
    }
}
