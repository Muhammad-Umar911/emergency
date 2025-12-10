using System;
using System.Collections.Generic;
using System.IO;

namespace DSA2021G43
{
    internal class CityManager
    {
        public static string FilePath { get; set; }
        public Dictionary<string, City> cityList;
        private static CityManager cityManager = null;

        private CityManager()
        {
            cityList = new Dictionary<string, City>();
        }

        public static CityManager getInstance()
        {
            if (cityManager == null)
                cityManager = new CityManager();

            return cityManager;
        }

        public City getCity(string id)
        {
            if (cityList.ContainsKey(id))
                return cityList[id];

            return null;
        }

        public void LoadCitiesData()
        {
            cityList.Clear();

            string[] lines = File.ReadAllLines(FilePath);

            for (int i = 1; i < lines.Length; i++)
            {
                string[] words = lines[i].Split(',');
                City city = new City(words[0], words[1]);
                cityList.Add(words[0], city);
            }
        }

        public void WriteCitiesData()
        {
            List<string> lines = new List<string>();
            lines.Add("Name,CallCenter");

            foreach (var c in cityList)
            {
                City city = c.Value;
                lines.Add($"{city.Name},{city.CallCenterID}");
            }

            File.WriteAllLines(FilePath, lines);
        }
    }
}
