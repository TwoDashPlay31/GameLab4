using System;

namespace GameLab2
{
    // Абстрактный базовый класс противника (бывший Enemy из ЛР2).
    // Реализует интерфейс IEnemy и хранит общие для всех типов данные.
    // TakeDamage сделан virtual: обычное поведение описано здесь,
    // а типы с особенностями переопределяют его через override.
    public abstract class CEnemy : IEnemy
    {
        public string Name { get; private set; }
        public string Icon { get; private set; }
        public BigNumber MaxHitPoints { get; private set; }
        public BigNumber CurrentHitPoints { get; protected set; }
        public BigNumber GoldReward { get; private set; }
        public bool IsDead { get; private set; }

        // Каждый тип обязан описать себя сам
        public abstract string TypeTitle { get; }

        protected CEnemy(string name, BigNumber maxHitPoints, BigNumber goldReward, string icon)
        {
            Name = name;
            MaxHitPoints = maxHitPoints;
            CurrentHitPoints = maxHitPoints;
            GoldReward = goldReward;
            Icon = icon;
            IsDead = false;
        }

        // Обычное получение урона (так ведёт себя CNormalEnemy)
        public virtual bool TakeDamage(BigNumber dmg, out BigNumber reward)
        {
            return ApplyDamage(dmg, out reward);
        }

        // Общая часть: вычесть урон из здоровья и проверить смерть.
        // protected — доступна наследникам, но не окну игры.
        protected bool ApplyDamage(BigNumber dmg, out BigNumber reward)
        {
            if (IsDead)
            {
                reward = new BigNumber("0");
                return false;
            }

            if (!(CurrentHitPoints > dmg))
            {
                CurrentHitPoints = new BigNumber("0");
                IsDead = true;
                reward = GoldReward;
                return true;
            }

            CurrentHitPoints = CurrentHitPoints - dmg;
            reward = new BigNumber("0");
            return false;
        }
    }
}
