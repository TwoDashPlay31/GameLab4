namespace GameLab2
{
    // Обычный противник: ничего не переопределяет, получает урон как в CEnemy
    public class CNormalEnemy : CEnemy
    {
        public CNormalEnemy(string name, BigNumber maxHitPoints, BigNumber goldReward, string icon)
            : base(name, maxHitPoints, goldReward, icon)
        {
        }

        public override string TypeTitle => "Обычный";
    }
}
