using System;
using System.Linq;
using System.Reflection;

namespace GameLab2
{
    // Фабрика противников через рефлексию.
    // Создаёт объект класса по его ИМЕНИ (строке) без switch по всем типам:
    // если добавить новый класс-наследник CEnemy, фабрику менять не нужно.
    public static class EnemyFactory
    {
        // typeName — имя класса ("CArmoredEnemy"),
        // args — параметры для его конструктора (у разных типов их разное количество)
        public static IEnemy CreateEnemy(string typeName, params object[] args)
        {
            // ищем среди всех классов нашей сборки класс с таким именем
            Type? type = Assembly.GetExecutingAssembly()
                .GetTypes()
                .FirstOrDefault(t => t.Name == typeName);

            if (type == null || type.IsAbstract || !typeof(IEnemy).IsAssignableFrom(type))
                throw new ArgumentException($"Неизвестный тип противника: {typeName}");

            // Activator сам подберёт конструктор под переданные аргументы
            return (IEnemy)Activator.CreateInstance(type, args)!;
        }
    }
}
