using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FloatingCityChallenge
{
    [Serializable]
    public class SolarStation : Building, IUpgradeable
    {
        public SolarStation()
        {
            Name = "Solar Station";
            ConstructionCost = 50;
            EnergyProduction = 20;
            Level = 1;
        }

        public override int GenerateEnergy()
        {
            return EnergyProduction * Level;
        }

        public void Upgrade()
        {
            if (Level < 5)
            {
                Level++;
            }
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Building Type: Solar Station");
        }
    }
}
