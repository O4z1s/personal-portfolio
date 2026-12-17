using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FloatingCityChallenge
{
    [Serializable]
    [System.Xml.Serialization.XmlInclude(typeof(SolarStation))]
    [System.Xml.Serialization.XmlInclude(typeof(SkyGarden))]
    [System.Xml.Serialization.XmlInclude(typeof(EnergyTower))]
    public abstract class Building
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int ConstructionCost { get; set; }

        public int EnergyProduction { get; set; }

        public int Level { get; set; }

        public Building()
        {
            Level = 1;
        }

        public Building(int id, string name,
            int constructionCost, int energyProduction, int level)
        {
            Id = id;
            Name = name;
            ConstructionCost = constructionCost;
            EnergyProduction = energyProduction;
            Level = level;
        }

        public abstract int GenerateEnergy();

        public virtual void DisplayInfo()
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine("Building ID: " + Id);
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Construction Cost: " + ConstructionCost);
            Console.WriteLine("Base Energy Production: " + EnergyProduction);
            Console.WriteLine("Current Level: " + Level);
            Console.WriteLine("Generated Energy: " + GenerateEnergy());
            Console.WriteLine("--------------------------------");
        }
    }
}
