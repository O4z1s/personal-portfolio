using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace FloatingCityChallenge
{
    [Serializable]
    public class CitySaveData
    {
        public string Name { get; set; }

        public int EnergyCredits { get; set; }

        public int DevelopmentPoints { get; set; }

        public CityTier CurrentTier { get; set; }

        [XmlArray("Buildings")]
        [XmlArrayItem("SolarStation", typeof(SolarStation))]
        [XmlArrayItem("SkyGarden", typeof(SkyGarden))]
        [XmlArrayItem("EnergyTower", typeof(EnergyTower))]
        public List<Building> Buildings { get; set; }

        public CitySaveData()
        {
            Buildings = new List<Building>();
        }

        private static string GetSavePath()
        {
            string folder = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Data");

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            return Path.Combine(folder, "CityBuildings.xml");
        }

        public static void Save()
        {
            try
            {
                City city = City.GetInstance();

                CitySaveData data = new CitySaveData();

                data.Name = city.Name;
                data.EnergyCredits = city.EnergyCredits;
                data.DevelopmentPoints = city.DevelopmentPoints;
                data.CurrentTier = city.CurrentTier;
                data.Buildings = city.Buildings;

                XmlSerializer serializer =
                    new XmlSerializer(typeof(CitySaveData));

                using (FileStream stream = new FileStream(
                    GetSavePath(), FileMode.Create))
                {
                    serializer.Serialize(stream, data);
                }

                Message.ShowSuccess("Game saved successfully!");
            }
            catch (Exception ex)
            {
                Message.ShowError("Save failed: " + ex.Message);
            }
        }

        public static void Load()
        {
            try
            {
                string path = GetSavePath();

                if (!File.Exists(path))
                {
                    Message.ShowError("Save file does not exist.");
                    return;
                }

                XmlSerializer serializer =
                    new XmlSerializer(typeof(CitySaveData));

                CitySaveData data;

                using (FileStream stream = new FileStream(
                    path, FileMode.Open))
                {
                    data = (CitySaveData)serializer.Deserialize(stream);
                }

                if (data == null || data.Buildings == null)
                {
                    Message.ShowError("Invalid save data.");
                    return;
                }

                City city = City.GetInstance();

                city.RestoreCity(
                    data.Name,
                    data.EnergyCredits,
                    data.DevelopmentPoints,
                    data.CurrentTier,
                    data.Buildings
                );

                city.UpdateCityTier();

                GameManager.gameOver =
                    city.CurrentTier == CityTier.Metropolis;

                Message.ShowSuccess("Game loaded successfully!");
            }
            catch (InvalidOperationException)
            {
                Message.ShowError("The XML save file is malformed or invalid.");
            }
            catch (Exception ex)
            {
                Message.ShowError("Load failed: " + ex.Message);
            }
        }
    }
}
