using System;

namespace GameLab2
{
    // Лечащийся противник: с шансом HealChance вместо получения урона
    // восстанавливает HealPercent % от максимального здоровья
    public class CHealingEnemy : CEnemy
    {
        private static Random rng = new Random();

        public double HealChance { get; private set; }  // 0..1
        public double HealPercent { get; private set; } // 1..100

        // Сработало ли лечение на последнем ударе (для сообщения в интерфейсе)
        public bool HealedLastHit { get; private set; }

        public CHealingEnemy(string name, BigNumber maxHitPoints, BigNumber goldReward, string icon,
                             double healChance, double healPercent)
            : base(name, maxHitPoints, goldReward, icon)
        {
            HealChance = Math.Clamp(healChance, 0, 1);
            HealPercent = Math.Clamp(healPercent, 1, 100);
        }

        public override string TypeTitle => $"Лечащийся (шанс {HealChance * 100:F0}%, +{HealPercent:F0}% HP)";

        // Своё поведение: иногда лечится вместо получения урона
        public override bool TakeDamage(BigNumber dmg, out BigNumber reward)
        {
            HealedLastHit = false;

            if (!IsDead && rng.NextDouble() < HealChance)
            {
                HealedLastHit = true;
                BigNumber healed = CurrentHitPoints + MaxHitPoints * (HealPercent / 100.0);
                // здоровье не может стать больше максимального
                CurrentHitPoints = healed > MaxHitPoints ? MaxHitPoints : healed;
                reward = new BigNumber("0");
                return false;
            }

            return ApplyDamage(dmg, out reward);
        }
    }
}
