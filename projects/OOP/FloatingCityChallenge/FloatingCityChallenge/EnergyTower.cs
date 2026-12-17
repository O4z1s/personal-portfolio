using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FloatingCityChallenge
{
    [Serializable]
    public class EnergyTower : Building, IUpgradeable
    {
        public EnergyTower()
        {
            Name = "Energy Tower";
            ConstructionCost = 100;
            EnergyProduction = 40;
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
