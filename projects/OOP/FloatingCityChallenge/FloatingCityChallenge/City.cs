using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FloatingCityChallenge
{
    public class City
    {
        private static City instance;

        public string Name { get; set; }

        public int EnergyCredits { get; set; }

        public int DevelopmentPoints { get; set; }

        public CityTier CurrentTier { get; set; }

        public List<Building> Buildings { get; set; }

        private City()
        {
            Name = "";
            EnergyCredits = 200;
            DevelopmentPoints = 0;
            CurrentTier = CityTier.Settlement;
            Buildings = new List<Building>();
        }

        public static City GetInstance()
        {
            if (instance == null)
            {
                instance = new City();
            }

            return instance;
        }

        public void InitializeCity(string name)
        {
            Name = name;
            EnergyCredits = 200;
            DevelopmentPoints = 0;
            CurrentTier = CityTier.Settlement;
            Buildings = new List<Building>();
        }

        public void AddBuilding(Building building)
        {
            Buildings.Add(building);
        }

        public Building FindBuilding(int id)
        {
            return Buildings.FirstOrDefault(b => b.Id == id);
        }

        public int GetNextBuildingId()
        {
            if (Buildings.Count == 0)
                return 1;

            return Buildings.Max(b => b.Id) + 1;
        }

        public void UpdateCityTier()
        {
            if (DevelopmentPoints >= 500)
            {
                CurrentTier = CityTier.Metropolis;
            }
            else if (DevelopmentPoints >= 250)
            {
                CurrentTier = CityTier.City;
            }
            else if (DevelopmentPoints >= 100)
            {
                CurrentTier = CityTier.Village;
            }
            else
            {
                CurrentTier = CityTier.Settlement;
            }
        }

        public int CalculateGeneratedEnergy()
        {
            int totalEnergy = 0;

            foreach (Building building in Buildings)
            {
                totalEnergy += building.GenerateEnergy();
            }

            return totalEnergy;
        }

        public void RestoreCity(string name, int credits,
            int points, CityTier tier, List<Building> buildings)
        {
            Name = name;
            EnergyCredits = credits;
            DevelopmentPoints = points;
            CurrentTier = tier;
            Buildings = buildings ?? new List<Building>();
        }
    }
}
