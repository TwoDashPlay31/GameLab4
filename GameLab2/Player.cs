using System;
using System.Collections.Generic;
using System.Text;

namespace GameLab2
{
    internal class Player
    {
        private int lvl;
        private BigNumber gold;
        private BigNumber damage;
        private double damageModifier;
        private BigNumber upgradeCost;
        private double upgradeModifier;

        // Перезарядка между атаками. Время считает отдельный класс CCountdownTimer,
        // игрок только хранит ссылку на него и спрашивает "готов ли удар".
        private const double baseCooldown = 1.0; // секунды
        private const double minCooldown = 0.1;
        private CCountdownTimer cooldownTimer;

        // Улучшение перезарядки за золото: каждый уровень даёт -10% к времени перезарядки
        private int cooldownLvl;
        private BigNumber cooldownUpgradeCost;

        // Активные эффекты от бонусных сфер (могут действовать одновременно)
        private List<CActiveEffect> effects = new List<CActiveEffect>();

        public int Lvl { get => lvl; private set => lvl = value; }
        public BigNumber Gold { get => gold; private set => gold = value; }
        public BigNumber Damage { get => damage; private set => damage = value; }
        public double DamageModifier { get => damageModifier; private set => damageModifier = value; }
        public BigNumber UpgradeCost { get => upgradeCost; private set => upgradeCost = value; }
        public double UpgradeModifier { get => upgradeModifier; private set => upgradeModifier = value; }

        public double CooldownTimeLeft => cooldownTimer.getTimeLeft();
        public double CooldownProgress => cooldownTimer.getProgress();
        public bool CanAttack => cooldownTimer.isReady();
        public int CooldownLvl => cooldownLvl;
        public BigNumber CooldownUpgradeCost => cooldownUpgradeCost;
        public double CurrentCooldown => GetCurrentCooldown();
        public BigNumber CurrentDamage => DealDamage();
        public IReadOnlyList<CActiveEffect> Effects => effects;

        // Сколько противников побеждено (влияет на силу следующих) — часть прогресса
        public int DefeatedCount { get; private set; }

        public Player()
        {
            lvl = 1;
            gold = new BigNumber("0");
            damage = new BigNumber("5");
            upgradeCost = new BigNumber("10");
            damageModifier = 1.5;
            upgradeModifier = 1.2;

            cooldownLvl = 1;
            cooldownTimer = new CCountdownTimer(baseCooldown);

            RecalculateStats();
        }

        // Конструктор для загрузки сохранённого прогресса (используется PlayerSaver).
        // : this() — сначала выполняется обычный конструктор, потом подставляем сохранённое.
        public Player(int lvl, BigNumber gold, int cooldownLvl, int defeatedCount) : this()
        {
            this.lvl = Math.Max(1, lvl);
            this.gold = gold;
            this.cooldownLvl = Math.Max(1, cooldownLvl);
            DefeatedCount = Math.Max(0, defeatedCount);
            RecalculateStats();
        }

        public void AddKill()
        {
            DefeatedCount++;
        }

        // Вызывается каждый тик игрового таймера
        public void Update(double delta)
        {
            // эффекты могут менять время перезарядки, поэтому пересчитываем его каждый тик
            cooldownTimer.setTargetTime(GetCurrentCooldown());
            cooldownTimer.update(delta);

            for (int i = effects.Count - 1; i >= 0; i--)
            {
                effects[i].update(delta);
                if (effects[i].isOver())
                    effects.RemoveAt(i);
            }
        }

        public void AddEffect(CActiveEffect effect)
        {
            effects.Add(effect);
        }

        // Время перезарядки = база * 0.9^(уровень-1) * множители всех активных эффектов
        private double GetCurrentCooldown()
        {
            double cooldown = GetCurrentCooldownWithoutEffects();
            foreach (CActiveEffect effect in effects)
                cooldown *= effect.CooldownMultiplier;
            return Math.Max(minCooldown, cooldown);
        }

        public bool TryUpgradeCooldown()
        {
            if (GetCurrentCooldownWithoutEffects() <= minCooldown) return false;

            if (TrySpendGold(cooldownUpgradeCost))
            {
                cooldownLvl++;
                RecalculateStats();
                return true;
            }
            return false;
        }

        private double GetCurrentCooldownWithoutEffects()
        {
            return baseCooldown * Math.Pow(0.9, cooldownLvl - 1);
        }

        // Попытка ударить: если перезарядка не закончилась — удара нет
        public bool TryAttack()
        {
            if (!cooldownTimer.isReady()) return false;

            cooldownTimer.reset();
            return true;
        }

        public void AddGold(BigNumber amount)
        {
            if (amount != null)
            {
                gold = gold + amount;
            }
        }

        public bool TryUpgrade()
        {
            if (TrySpendGold(upgradeCost))
            {
                lvl++;
                RecalculateStats();
                return true;
            }
            return false;
        }

        // Урон с учётом активных эффектов (например, сфера "Урон x2")
        public BigNumber DealDamage()
        {
            BigNumber total = CalculateTotalDamage();
            foreach (CActiveEffect effect in effects)
            {
                if (effect.DamageMultiplier != 1.0)
                    total = total * effect.DamageMultiplier;
            }
            return total;
        }

        private void RecalculateStats()
        {
            damage = CalculateTotalDamage();
            upgradeCost = CalculateNextUpgradeCost();
            cooldownUpgradeCost = CalculateCooldownUpgradeCost();
        }

        // Стоимость улучшения перезарядки: 20, 30, 45, ... (каждый раз x1.5)
        private BigNumber CalculateCooldownUpgradeCost()
        {
            BigNumber cost = new BigNumber("20");
            for (int i = 1; i < cooldownLvl; i++)
                cost = cost * 1.5;
            return cost;
        }

        private BigNumber CalculateNextUpgradeCost()
        {

            BigNumber currentCost = new BigNumber("10");

            for (int i = 1; i < lvl; i++)
            {
                double currentMultiplier = upgradeModifier * i;
                currentCost = currentCost * currentMultiplier;
            }
            return currentCost;
        }

        private BigNumber CalculateTotalDamage()
        {
            BigNumber baseDamage = new BigNumber("5");

            for (int i = 1; i < lvl; i++)
            {
                baseDamage = baseDamage * damageModifier;
            }
            return baseDamage;
        }

        private bool TrySpendGold(BigNumber amount)
        {

            if (amount > gold)
            {
                return false;
            }

            gold = gold - amount;
            return true;
        }
    }
}
