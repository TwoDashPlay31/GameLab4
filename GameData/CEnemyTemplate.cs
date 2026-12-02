namespace GameData
{
    // Шаблон противника (то, что создаётся в редакторе и хранится в JSON).
    // Класс абстрактный: "просто противника" не бывает, есть только конкретные
    // типы (обычный, бронированный, лечащийся). Создать new CEnemyTemplate() нельзя.
    // Общие данные и проверки значений описаны здесь один раз для всех типов.
    public abstract class CEnemyTemplate
    {
        private string name = "unknown";
        private string iconName = "";
        private int baseLife = 100;
        private double lifeModifier = 0.1;
        private int baseGold = 10;
        private double goldModifier = 0.1;
        private double spawnChance = 0.5;

        public string Name
        {
            get { return name; }
            set { if (!string.IsNullOrWhiteSpace(value)) name = value; else name = "unknown"; }
        }

        public string IconName
        {
            get { return iconName; }
            set { iconName = value ?? ""; }
        }

        public int BaseLife
        {
            get { return baseLife; }
            set { if (value > 0) baseLife = value; else baseLife = 100; }
        }

        public double LifeModifier
        {
            get { return lifeModifier; }
            set { if (value >= 0) lifeModifier = value; else lifeModifier = 0.1; }
        }

        public int BaseGold
        {
            get { return baseGold; }
            set { if (value > 0) baseGold = value; else baseGold = 10; }
        }

        public double GoldModifier
        {
            get { return goldModifier; }
            set { if (value >= 0) goldModifier = value; else goldModifier = 0.1; }
        }

        public double SpawnChance
        {
            get { return spawnChance; }
            set { if (value >= 0) spawnChance = value; else spawnChance = 0; }
        }

        // Название типа для показа в редакторе ("Обычный", "Бронированный"...)
        public abstract string TypeTitle();

        // Имя класса противника в игре, который соответствует этому шаблону:
        // CArmoredEnemyTemplate -> CArmoredEnemy. По этому имени игра создаёт
        // противника через фабрику (рефлексию).
        public string GetEnemyTypeName()
        {
            return GetType().Name.Replace("Template", "");
        }

        // Дополнительные параметры конструктора противника в игре.
        // У обычного их нет, наследники с особенностями переопределяют метод.
        public virtual object[] GetExtraArgs()
        {
            return new object[0];
        }
    }

    // Обычный противник — ничего своего не добавляет
    public class CNormalEnemyTemplate : CEnemyTemplate
    {
        public override string TypeTitle() { return "Обычный"; }
    }

    // Бронированный противник: броня в процентах срезает получаемый урон
    public class CArmoredEnemyTemplate : CEnemyTemplate
    {
        private double armor = 25;

        public double Armor
        {
            get { return armor; }
            set { if (value > 0 && value < 100) armor = value; else armor = 25; }
        }

        public override string TypeTitle() { return "Бронированный"; }

        public override object[] GetExtraArgs()
        {
            return new object[] { Armor };
        }
    }

    // Лечащийся противник: с шансом HealChance вместо получения урона
    // восстанавливает HealPercent процентов от максимального здоровья
    public class CHealingEnemyTemplate : CEnemyTemplate
    {
        private double healChance = 0.2;
        private double healPercent = 10;

        public double HealChance
        {
            get { return healChance; }
            set { if (value >= 0 && value <= 1) healChance = value; else healChance = 0.2; }
        }

        public double HealPercent
        {
            get { return healPercent; }
            set { if (value > 0 && value <= 100) healPercent = value; else healPercent = 10; }
        }

        public override string TypeTitle() { return "Лечащийся"; }

        public override object[] GetExtraArgs()
        {
            return new object[] { HealChance, HealPercent };
        }
    }
}
