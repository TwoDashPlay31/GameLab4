using System;
using System.Collections.Generic;
using GameData;

namespace EnemyEditor
{
    // Список шаблонов противников в редакторе.
    // Хранит противников РАЗНЫХ типов в одном списке через базовый тип CEnemyTemplate.
    public class CEnemyTemplateList
    {
        private List<CEnemyTemplate> enemies;

        // Сохранение/загрузка — через интерфейс. Чтобы перейти, например, на XML,
        // достаточно заменить new JsonEnemySaver() на другую реализацию ISaveList.
        private readonly ISaveList<List<CEnemyTemplate>> _serializer = new JsonEnemySaver();

        public CEnemyTemplateList()
        {
            enemies = new List<CEnemyTemplate>();
        }

        public int Count => enemies.Count;

        public void AddEnemy(CEnemyTemplate enemy)
        {
            enemies.Add(enemy);
        }

        public CEnemyTemplate? GetEnemyByName(string name)
        {
            foreach (var enemy in enemies)
            {
                if (enemy.Name == name)
                    return enemy;
            }
            return null;
        }

        public CEnemyTemplate? GetEnemyByIndex(int id)
        {
            if (id >= 0 && id < enemies.Count)
                return enemies[id];

            return null;
        }

        public void DeleteEnemyByName(string name)
        {
            CEnemyTemplate? enemy = GetEnemyByName(name);
            if (enemy != null)
                enemies.Remove(enemy);
        }

        public void DeleteEnemyByIndex(int id)
        {
            if (id >= 0 && id < enemies.Count)
                enemies.RemoveAt(id);
        }

        public void EditEnemyByIndex(int id, CEnemyTemplate updatedEnemy)
        {
            if (id >= 0 && id < enemies.Count)
                enemies[id] = updatedEnemy;
        }

        // Строки для списка в окне: "Имя — Тип"
        public List<string> GetListOfEnemyNames()
        {
            List<string> names = new List<string>();
            foreach (var enemy in enemies)
                names.Add($"{enemy.Name} — {enemy.TypeTitle()}"); // TypeTitle() у каждого типа свой
            return names;
        }

        public void SaveToJson(string path)
        {
            _serializer.Save(enemies, path);
        }

        public void LoadFromJson(string path)
        {
            enemies = _serializer.Load(path);
        }
    }
}
