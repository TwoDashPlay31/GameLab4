using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
using System.IO;
using System.Text.Json;

namespace EnemyEditor
{
    public class CEnemyTemplateList
    {
        //Список противников из класса CEnemyTemplate
        List<CEnemyTemplate> enemies;
        public CEnemyTemplateList()
        {
            enemies = new List<CEnemyTemplate>();
        }

        public void AddEnemy(string name, string iconName, int baseLife, double lifeModifier, int baseGold, double goldModifier, double spawnChance)
        {
            CEnemyTemplate newEnemy = new CEnemyTemplate(name, iconName, baseLife, lifeModifier, baseGold, goldModifier, spawnChance);

            enemies.Add(newEnemy);
        }

        public CEnemyTemplate GetEnemyByName(string name)
        {
            foreach (var enemy in enemies)
            {
                if (enemy.Name == name)
                {
                    return enemy;
                }
            }
            return null;
        }

        public CEnemyTemplate GetEnemyByIndex(int id)
        {
            if (id >= 0 && id < enemies.Count)
            {
                return enemies[id]; 
            }

            return null;
        }

        public void DeleteEnemyByName(string name)
        {
            foreach (var enemy in enemies)
            {
                if (enemy.Name == name)
                {
                    enemies.Remove(enemy);
                    return;
                }
            }
            return;
        }

        public void DeleteEnemyByIndex(int id)
        {
            if (id >= 0 && id < enemies.Count)
            {
                enemies.RemoveAt(id);
                return;
            }

            return;
        }

        public void EditEnemyByIndex(int id, CEnemyTemplate updatedEnemy)
        {
            if (id >= 0 && id < enemies.Count)
            {
                enemies[id] = updatedEnemy; 
            }
        }

        public List<string> GetListOfEnemyNames()
        {
            List<string> names = new List<string>();

            foreach (var enemy in enemies)
            {
                names.Add(enemy.Name);
            }

            return names;
        }

        public void SaveToJson(string path)
        {
            
            string jsonString = JsonSerializer.Serialize(enemies);

            
            File.WriteAllText(path, jsonString);
        }

        public void LoadFromJson(string path)
        {
            if (!File.Exists(path)) return;

            string jsonFromFile = File.ReadAllText(path);

            enemies.Clear();

            using (JsonDocument doc = JsonDocument.Parse(jsonFromFile))
            {

                foreach (JsonElement element in doc.RootElement.EnumerateArray())
                {
                    string name = element.GetProperty("Name").GetString();
                    string iconName = element.GetProperty("IconName").GetString();
                    int baseLife = element.GetProperty("BaseLife").GetInt32();
                    double lifeModifier = element.GetProperty("LifeModifier").GetDouble();
                    int baseGold = element.GetProperty("BaseGold").GetInt32();
                    double goldModifier = element.GetProperty("GoldModifier").GetDouble();
                    double spawnChance = element.GetProperty("SpawnChance").GetDouble();

                    CEnemyTemplate enemy = new CEnemyTemplate(name, iconName, baseLife, lifeModifier, baseGold, goldModifier, spawnChance);
                    enemies.Add(enemy);
                }
            }
        }
    }
}
