using System;
using System.Collections.Generic;
using System.Linq;
using GameData;

namespace GameLab2
{
    // Хранилище шаблонов противников и выбор следующего противника.
    // Шаблоны (CEnemyTemplate) загружаются из того же JSON, что сохраняет редактор,
    // через интерфейс ISaveList — EnemyList не знает, как именно читается файл.
    class EnemyList
    {
        private List<CEnemyTemplate> templates = new List<CEnemyTemplate>();
        private readonly ISaveList<List<CEnemyTemplate>> _loader = new JsonEnemySaver();
        private Random rng = new Random();
        private CEnemyTemplate? lastTemplate;

        public int Count => templates.Count;

        public void LoadFromJson(string path)
        {
            templates = _loader.Load(path);
            NormalizeChances();
        }

        private void NormalizeChances()
        {
            if (templates.Count == 0) return;

            double sum = 0;
            for (int i = 0; i < templates.Count; i++)
                sum += templates[i].SpawnChance;

            if (sum > 0)
            {
                for (int i = 0; i < templates.Count; i++)
                    templates[i].SpawnChance /= sum;
            }
        }

        private CEnemyTemplate? FindByChance(double chance)
        {
            double sum = 0;
            for (int i = 0; i < templates.Count; i++)
            {
                sum += templates[i].SpawnChance;
                if (sum >= chance) return templates[i];
            }
            return templates.Count > 0 ? templates[0] : null;
        }

        public IEnemy GetNextEnemy(int defeatedCount)
        {
            lastTemplate = FindByChance(rng.NextDouble());
            return CreateFromTemplate(lastTemplate, defeatedCount);
        }

        // Тот же противник ещё раз (кнопка "Повторить")
        public IEnemy RepeatLast(int defeatedCount)
        {
            return CreateFromTemplate(lastTemplate, defeatedCount);
        }

        private IEnemy CreateFromTemplate(CEnemyTemplate? template, int defeatedCount)
        {
            if (template == null)
            {
                return EnemyFactory.CreateEnemy("CNormalEnemy",
                    "Заглушка", new BigNumber("100"), new BigNumber("10"), "");
            }

            BigNumber hpValue = new BigNumber(template.BaseLife.ToString());
            BigNumber goldValue = new BigNumber(template.BaseGold.ToString());

            for (int k = 0; k < defeatedCount; k++)
            {
                hpValue = hpValue * (1.0 + template.LifeModifier);
                goldValue = goldValue * (1.0 + template.GoldModifier);
            }

            // общие параметры конструктора + особые параметры типа (броня, шанс лечения...)
            object[] baseArgs = { template.Name, hpValue, goldValue, template.IconName };
            object[] args = baseArgs.Concat(template.GetExtraArgs()).ToArray();

            // CArmoredEnemyTemplate -> "CArmoredEnemy" -> фабрика создаёт нужный класс
            return EnemyFactory.CreateEnemy(template.GetEnemyTypeName(), args);
        }
    }
}
