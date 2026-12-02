namespace GameLab2
{
    // Интерфейс противника в игре: КОНТРАКТ — что умеет любой противник.
    // Окно игры работает с противником только через IEnemy и не знает,
    // обычный он, бронированный или лечащийся.
    public interface IEnemy
    {
        string Name { get; }
        string Icon { get; }
        string TypeTitle { get; }            // описание типа для интерфейса
        BigNumber MaxHitPoints { get; }
        BigNumber CurrentHitPoints { get; }
        BigNumber GoldReward { get; }
        bool IsDead { get; }

        // Получить урон. true — противник погиб, в reward награда за него
        bool TakeDamage(BigNumber damage, out BigNumber reward);
    }
}
