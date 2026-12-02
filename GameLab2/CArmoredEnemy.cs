namespace GameLab2
{
    // Бронированный противник: броня (в процентах) уменьшает каждый удар
    public class CArmoredEnemy : CEnemy
    {
        public double Armor { get; private set; } // 0..90 %

        public CArmoredEnemy(string name, BigNumber maxHitPoints, BigNumber goldReward, string icon, double armor)
            : base(name, maxHitPoints, goldReward, icon)
        {
            if (armor < 0) armor = 0;
            if (armor > 90) armor = 90;
            Armor = armor;
        }

        public override string TypeTitle => $"Бронированный (броня {Armor:F0}%)";

        // Своё поведение: урон уменьшается на процент брони, но минимум 1
        public override bool TakeDamage(BigNumber dmg, out BigNumber reward)
        {
            BigNumber reduced = dmg * (1.0 - Armor / 100.0);
            if (!(reduced > new BigNumber("0")))
                reduced = new BigNumber("1");

            return ApplyDamage(reduced, out reward);
        }
    }
}
