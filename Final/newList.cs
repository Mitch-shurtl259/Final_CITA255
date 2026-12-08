using System;
using System.IO;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text.Json;

namespace Final
{
    public static class newList
    {
        public static ObservableCollection<StatSheet> userList { get; } = new ObservableCollection<StatSheet>();

        public static string WarrioirsStats = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "WarrioirsStats.Json");

        public static void Load()
        {
            if (!File.Exists("WarrioirsStats")) return;
            string json = File.ReadAllText("WarrioirsStats");
            List<StatSheet> saved =
            JsonSerializer.Deserialize<List<StatSheet>>(json);

            userList.Clear();

            if (saved != null)
            {
                foreach (StatSheet q in saved)
                {
                    userList.Add(q);
                }
            }
            newList.Save();
        }
        public static void Save()
        {
            string json = JsonSerializer.Serialize(userList);
            string filepath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "WarrioirsStats.json");
            File.WriteAllText(filepath, json);
        }
      
       
        public static void RemoveLast()
        {
            if (userList.Count > 0)
                userList.RemoveAt(userList.Count - 1);
            Save();
        }

    }
}



