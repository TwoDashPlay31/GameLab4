using System.Windows;
using System.Windows.Input;
using System.IO;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace GameLab2
{
    public partial class MainWindow : Window
    {
        private Player _player;
        private IEnemy _currentEnemy;
        private EnemyList _enemyStorage;

        // Прогресс игрока сохраняется через интерфейс ISaveList<Player>
        private readonly GameData.ISaveList<Player> _playerSaver = new PlayerSaver();
        private readonly string progressPath = Path.Combine(AppContext.BaseDirectory, "progress.json");

        // Бонусные сферы и игровой таймер (перенесено из GameLab3)
        private CBonusController _bonusController;
        private DispatcherTimer _timer;
        private const double TickSeconds = 0.05;

        string jsonPath = Path.Combine(AppContext.BaseDirectory, "icons", "enemies.json");

        public MainWindow()
        {
            InitializeComponent();

            _player = new Player();
            _enemyStorage = new EnemyList();
            _bonusController = new CBonusController(new Size(0, 0));

            _enemyStorage.LoadFromJson(jsonPath);

            SpawnNewEnemy();

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(TickSeconds);
            _timer.Tick += Timer_Tick;
            _timer.Start();

            AddLog("Игра началась!");
        }

        // Каждый тик: перезарядка, эффекты, появление/исчезновение сфер
        private void Timer_Tick(object? sender, EventArgs e)
        {
            _player.Update(TickSeconds);
            _bonusController.update(TickSeconds, BonusCanvas, GoldForSphere());
            UpdateCooldownUI();
            UpdateEffectsUI();
            PlayerDamage.Text = _player.CurrentDamage.ToString(); // урон меняется, когда эффект заканчивается
        }

        // Сколько золота даёт жёлтая сфера — половина награды за текущего врага
        private BigNumber GoldForSphere()
        {
            return _currentEnemy.GoldReward / 2.0;
        }

        private void BonusCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            _bonusController.setSceneSize(e.NewSize);
        }

        private void SpawnNewEnemy()
        {
            _currentEnemy = _enemyStorage.GetNextEnemy(_player.DefeatedCount);
            UpdateUI();
        }

        private void SaveProgress_Click(object sender, RoutedEventArgs e)
        {
            _playerSaver.Save(_player, progressPath);
            AddLog("Прогресс сохранён");
        }

        private void LoadProgress_Click(object sender, RoutedEventArgs e)
        {
            if (!File.Exists(progressPath))
            {
                AddLog("Сохранения ещё нет");
                return;
            }

            _player = _playerSaver.Load(progressPath);
            AddLog($"Прогресс загружен: уровень {_player.Lvl}, золото {_player.Gold}");
            SpawnNewEnemy();
        }

        // Клик по зоне: сначала проверяем сферы, если мимо — атакуем врага
        private void Zone_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Point mousePosition = e.GetPosition(BonusCanvas);

            CCollectable? sphere = _bonusController.mouseClick(mousePosition, BonusCanvas, _player);
            if (sphere != null)
            {
                AddLog($"Сфера: {sphere.Title}");
                UpdateUI();
                return;
            }

            DealDamage();
        }

        private void DealDamage()
        {
            // между атаками есть перезарядка
            if (!_player.TryAttack())
                return;

            BigNumber damage = _player.DealDamage();

            // TakeDamage вызывается через интерфейс IEnemy — сработает версия нужного типа
            bool isDead = _currentEnemy.TakeDamage(damage, out BigNumber reward);

            if (_currentEnemy is CHealingEnemy healing && healing.HealedLastHit)
                AddLog($"{_currentEnemy.Name} вылечился!");

            if (isDead)
            {
                _player.AddGold(reward);
                AddLog($"{_currentEnemy.Name} побеждён, +{reward} золота");
                _player.AddKill();
                SpawnNewEnemy();
            }

            UpdateUI();
        }

        private void UpgradeClick(object sender, RoutedEventArgs e)
        {
            if (_player.TryUpgrade())
                AddLog($"Урон улучшен, уровень {_player.Lvl}");
            UpdateUI();
        }

        private void UpgradeCooldownClick(object sender, RoutedEventArgs e)
        {
            if (_player.TryUpgradeCooldown())
                AddLog($"Перезарядка улучшена: {_player.CurrentCooldown:F2} с");
            UpdateUI();
        }

        private void UpdateCooldownUI()
        {
            CooldownBar.Value = _player.CooldownProgress;
            TxtCooldown.Text = _player.CanAttack ? "готово" : $"{_player.CooldownTimeLeft:F1} с";
        }

        private void UpdateEffectsUI()
        {
            EffectsList.Items.Clear();
            foreach (CActiveEffect effect in _player.Effects)
                EffectsList.Items.Add($"{effect.Name} — осталось {effect.getTimeLeft():F1} с");
        }

        private void AddLog(string message)
        {
            LogList.Items.Insert(0, message);
        }

        private void UpdateUI()
        {
            if (_player == null || _currentEnemy == null) return;

            PlayerDamage.Text = _player.CurrentDamage.ToString();
            PlayerGold.Text = _player.Gold.ToString();
            PlayerLevel.Text = _player.Lvl.ToString();

            EnemyHitPoint.Text = _currentEnemy.CurrentHitPoints.ToString();
            EnemyName.Text = _currentEnemy.Name;
            EnemyType.Text = _currentEnemy.TypeTitle;
            GoldFromenemy.Text = _currentEnemy.GoldReward.ToString();
            UpgradeCost.Text = $"цена: {_player.UpgradeCost}";
            TxtCooldownLevel.Text = $"Перезарядка ({_player.CurrentCooldown:F2} с)";
            CooldownUpgradeCost.Text = $"цена: {_player.CooldownUpgradeCost}";

            ShowEnemyImage();
        }

        private void ShowEnemyImage()
        {
            if (!string.IsNullOrEmpty(_currentEnemy.Icon))
            {
                try
                {
                    string iconName = _currentEnemy.Icon.Replace("\"", "").Trim();
                    string cleanPath = FindIconPath(iconName);

                    if (System.IO.File.Exists(cleanPath))
                    {
                        BitmapImage bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(cleanPath, UriKind.Absolute);
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();

                        EnemyImage.Source = bitmap;
                    }
                    else
                    {
                        EnemyName.Text = "Файл картинки не найден по пути!";
                        EnemyImage.Source = null;
                    }
                }
                catch (Exception ex)
                {
                    EnemyName.Text = $"Ошибка картинки: {ex.Message}";
                    EnemyImage.Source = null;
                }
            }
        }

        // Редактор сохраняет только имя файла иконки ("goblin_1.png"),
        // поэтому если файла нет по прямому пути — ищем его во всей папке icons
        private string FindIconPath(string iconName)
        {
            string path = System.IO.Path.IsPathRooted(iconName)
                ? iconName
                : System.IO.Path.Combine(AppContext.BaseDirectory, iconName);
            if (File.Exists(path)) return path;

            string iconsDir = System.IO.Path.Combine(AppContext.BaseDirectory, "icons");
            if (Directory.Exists(iconsDir))
            {
                string[] found = Directory.GetFiles(iconsDir, System.IO.Path.GetFileName(iconName), SearchOption.AllDirectories);
                if (found.Length > 0) return found[0];
            }
            return path;
        }

        private void NextEnemy(object sender, RoutedEventArgs e) => SpawnNewEnemy();
        private void RepeatEnemy(object sender, RoutedEventArgs e)
        {
            if (_currentEnemy == null) return;

            _currentEnemy = _enemyStorage.RepeatLast(_player.DefeatedCount);

            UpdateUI();
        }
    }
}
