using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FloatingCityChallenge
{
    public static class BuildingFactory
    {
        public static Building CreateBuilding(int choice)
        {
            switch (choice)
            {
                case 1:
                    return new SolarStation();

                case 2:
                    return new SkyGarden();

                case 3:
                    return new EnergyTower();

                default:
                    throw new ArgumentException(
                        "Invalid building choice.");
            }
        }
    }
}
