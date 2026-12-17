using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FloatingCityChallenge
{
    [Serializable]
    public class SkyGarden : Building, IUpgradeable
    {
        public SkyGarden()
        {
            Name = "Sky Garden";
            ConstructionCost = 70;
            EnergyProduction = 10;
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
    }
}
