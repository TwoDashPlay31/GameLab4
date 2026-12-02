using System.Text.Json;
using System.Text.Json.Serialization;

namespace GameData
{
    // Свой конвертер для полиморфной (де)сериализации списка шаблонов.
    // Проблема: в списке List<CEnemyTemplate> лежат объекты разных классов.
    // Если сохранить их "как есть", при загрузке будет непонятно, какой класс создавать.
    // Решение: при записи добавляем поле-дискриминатор "$type" с именем класса,
    // при чтении смотрим на "$type" и создаём нужный класс.
    public class EnemyTemplateConverter : JsonConverter<CEnemyTemplate>
    {
        // ЧТЕНИЕ (загрузка): JSON -> объект нужного типа
        public override CEnemyTemplate Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            JsonDocument jsonDoc = JsonDocument.ParseValue(ref reader);
            try
            {
                string json = jsonDoc.RootElement.GetRawText();

                // Старые файлы (ЛР1-2) сохранены без "$type" — считаем их обычными противниками
                string type = "CNormalEnemyTemplate";
                if (jsonDoc.RootElement.TryGetProperty("$type", out JsonElement typeElement))
                    type = typeElement.GetString() ?? type;

                switch (type)
                {
                    case "CNormalEnemyTemplate":
                        return JsonSerializer.Deserialize<CNormalEnemyTemplate>(json, options)!;
                    case "CArmoredEnemyTemplate":
                        return JsonSerializer.Deserialize<CArmoredEnemyTemplate>(json, options)!;
                    case "CHealingEnemyTemplate":
                        return JsonSerializer.Deserialize<CHealingEnemyTemplate>(json, options)!;
                    default:
                        // новый тип забыли добавить в switch — сообщаем об этом явно
                        throw new NotSupportedException($"Неизвестный тип противника: {type}");
                }
            }
            finally
            {
                jsonDoc.Dispose();
            }
        }

        // ЗАПИСЬ (сохранение): объект -> JSON с полем "$type" в начале
        public override void Write(Utf8JsonWriter writer, CEnemyTemplate value, JsonSerializerOptions options)
        {
            string type = value.GetType().Name;

            // сериализуем как КОНКРЕТНЫЙ тип (value.GetType()), чтобы попали и его свойства (Armor и т.д.)
            string json = JsonSerializer.Serialize(value, value.GetType(), options);
            JsonDocument jsonDoc = JsonDocument.Parse(json);
            try
            {
                writer.WriteStartObject();
                writer.WriteString("$type", type);
                foreach (JsonProperty property in jsonDoc.RootElement.EnumerateObject())
                    property.WriteTo(writer);
                writer.WriteEndObject();
            }
            finally
            {
                jsonDoc.Dispose();
            }
        }
    }
}
