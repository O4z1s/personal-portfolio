using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FloatingCityChallenge
{
    public static class GameManager
    {
        public static bool gameOver = false;
        public static bool gameQuit = false;

        public static void StartGame(string name)
        {
            City city = City.GetInstance();

            city.InitializeCity(name);

            gameOver = false;
            gameQuit = false;

            Message.ShowSuccess("Welcome to " + city.Name + "!");

            Console.WriteLine("Starting Credits: " + city.EnergyCredits);

            Console.WriteLine("Development Points: " + city.DevelopmentPoints);

            Console.WriteLine("Current Tier: " + city.CurrentTier);
        }

        public static void StartActionInTheGame()
        {
            City city = City.GetInstance();

            city.UpdateCityTier();

            if (city.CurrentTier == CityTier.Metropolis && !gameOver)
            {
                gameOver = true;

                Message.ShowSuccess("Congratulations! Your city has reached " + "METROPOLIS!");

                Message.ShowSuccess("You have won Floating City Challenge!");
            }
        }

        private static int GetConstructionPoints(Building building)
        {
            if (building is SolarStation)
                return 25;

            if (building is SkyGarden)
                return 40;

            if (building is EnergyTower)
                return 60;

            return 0;
        }

        public static void ConstructBuilding(int choice)
        {
            City city = City.GetInstance();

            try
            {
                Building building = BuildingFactory.CreateBuilding(choice);

                if (city.EnergyCredits < building.ConstructionCost)
                {
                    Message.ShowError( "Insufficient Energy Credits!");
                    return;
                }

                city.EnergyCredits -= building.ConstructionCost;

                building.Id = city.GetNextBuildingId();

                city.AddBuilding(building);

                int points = GetConstructionPoints(building);

                city.DevelopmentPoints += points;

                Message.ShowSuccess(building.Name + " constructed successfully!");

                Console.WriteLine("Building ID: " + building.Id);

                Console.WriteLine("Credits Remaining: " + city.EnergyCredits);

                Console.WriteLine("Development Points Earned: " + points);

                StartActionInTheGame();
            }
            catch (ArgumentException ex)
            {
                Message.ShowError(ex.Message);
            }
        }

        public static void GenerateEnergy()
        {
            City city = City.GetInstance();

            if (city.Buildings.Count == 0)
            {
                Message.ShowError("There are no buildings to generate energy.");
                return;
            }

            int totalEnergy = city.CalculateGeneratedEnergy();

            city.EnergyCredits += totalEnergy;

            Message.ShowSuccess("Energy generated successfully!");

            Console.WriteLine("Total Energy Generated: " + totalEnergy);

            Console.WriteLine("Available Credits: " + city.EnergyCredits);
        }

        public static void UpgradeBuilding(int id)
        {
            City city = City.GetInstance();

            Building building = city.FindBuilding(id);

            if (building == null)
            {
                Message.ShowError("Building ID not found.");
                return;
            }

            if (building.Level >= 5)
            {
                Message.ShowError("Building has already reached maximum level.");
                return;
            }

            const int upgradeCost = 30;

            if (city.EnergyCredits < upgradeCost)
            {
                Message.ShowError("Insufficient credits for upgrade.");
                return;
            }

            IUpgradeable upgradeable =
                building as IUpgradeable;

            if (upgradeable == null)
            {
                Message.ShowError("This building cannot be upgraded.");
                return;
            }

            city.EnergyCredits -= upgradeCost;

            upgradeable.Upgrade();

            city.DevelopmentPoints += 15;

            Message.ShowSuccess(building.Name + " upgraded successfully!");

            Console.WriteLine("Building ID: " + building.Id);

            Console.WriteLine("New Level: " + building.Level);

            Console.WriteLine("Credits Remaining: " + city.EnergyCredits);

            Console.WriteLine("Development Points: " + city.DevelopmentPoints);

            StartActionInTheGame();
        }

        public static void ShowAllBuildings()
        {
            City city = City.GetInstance();

            if (city.Buildings.Count == 0)
            {
                Message.ShowError("No buildings constructed yet.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("========== BUILDINGS ==========");

            foreach (Building building in city.Buildings)
            {
                building.DisplayInfo();
            }
        }

        public static void SaveGame()
        {
            CitySaveData.Save();
        }

        public static void LoadGame()
        {
            CitySaveData.Load();
        }
    }
}
