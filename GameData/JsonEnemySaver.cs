using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace GameData
{
    // Реализация ISaveList для списка шаблонов противников в формате JSON.
    // Конвертер подключается в опциях — и тогда каждый элемент списка
    // проходит через EnemyTemplateConverter (там и происходит полиморфизм).
    public class JsonEnemySaver : ISaveList<List<CEnemyTemplate>>
    {
        private readonly JsonSerializerOptions _options;

        public JsonEnemySaver()
        {
            _options = new JsonSerializerOptions
            {
                WriteIndented = true,
                // чтобы русские имена сохранялись буквами, а не з...
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
                Converters = { new EnemyTemplateConverter() }
            };
        }

        public List<CEnemyTemplate> Load(string path)
        {
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<List<CEnemyTemplate>>(json, _options) ?? new List<CEnemyTemplate>();
            }
            return new List<CEnemyTemplate>();
        }

        public void Save(List<CEnemyTemplate> data, string path)
        {
            string json = JsonSerializer.Serialize(data, _options);
            File.WriteAllText(path, json);
        }
    }
}
