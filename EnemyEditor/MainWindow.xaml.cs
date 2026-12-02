using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using GameData;
using Microsoft.Win32;

namespace EnemyEditor
{
    public partial class MainWindow : Window
    {
        CEnemyTemplateList enemyList = new CEnemyTemplateList();
        List<EnemyIcon> enemyIcons = new List<EnemyIcon>();

        public MainWindow()
        {
            InitializeComponent();
        }

        // ---------- Иконки ----------

        private void SelectFolderButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFolderDialog dialog = new OpenFolderDialog()
            {
                Title = "Выберите папку с иконками противников",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
            };

            if (dialog.ShowDialog() == true)
            {
                LoadIconsFromFolder(dialog.FolderName);
                DisplayIcons();
            }
        }

        private void LoadIconsFromFolder(string path)
        {
            string[] files = Directory.GetFiles(path, "*.png");

            enemyIcons.Clear();
            foreach (string file in files)
            {
                enemyIcons.Add(new EnemyIcon
                {
                    Name = System.IO.Path.GetFileName(file),
                    ImagePath = file
                });
            }
        }

        private void DisplayIcons()
        {
            IconsListBox.Items.Clear();

            foreach (EnemyIcon icon in enemyIcons)
            {
                Image img = new Image()
                {
                    Source = new BitmapImage(new Uri(icon.ImagePath)),
                    Height = 48,
                    Width = 48,
                    Margin = new Thickness(4),
                    ToolTip = icon.Name
                };
                System.Windows.Media.RenderOptions.SetBitmapScalingMode(img, System.Windows.Media.BitmapScalingMode.NearestNeighbor);

                IconsListBox.Items.Add(img);
            }
            StatusText.Text = $"Загружено иконок: {enemyIcons.Count}";
        }

        private void IconsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IconsListBox.SelectedItem is Image selectedImage)
            {
                // в шаблон пишем только имя файла — игра сама найдёт его в своей папке icons
                IconNameTextBox.Text = System.IO.Path.GetFileName(selectedImage.Source.ToString());
            }
        }

        // ---------- Тип противника ----------

        // Показываем только те поля, которые есть у выбранного типа
        private void TypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ArmorPanel == null || HealPanel == null) return; // окно ещё не построено

            ArmorPanel.Visibility = TypeComboBox.SelectedIndex == 1 ? Visibility.Visible : Visibility.Collapsed;
            HealPanel.Visibility = TypeComboBox.SelectedIndex == 2 ? Visibility.Visible : Visibility.Collapsed;
        }

        // Числа можно вводить и через запятую, и через точку
        private static bool TryParseNumber(string text, out double value)
        {
            return double.TryParse(text.Trim().Replace(',', '.'), NumberStyles.Float,
                                   CultureInfo.InvariantCulture, out value);
        }

        // Собирает шаблон нужного типа из полей формы. null — если поля заполнены неверно.
        private CEnemyTemplate? ReadTemplateFromForm()
        {
            string enemyName = EnemyNameTextBox.Text.Trim();
            if (string.IsNullOrEmpty(enemyName))
            {
                MessageBox.Show("Введите имя противника!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return null;
            }

            string iconName = IconNameTextBox.Text.Trim();
            if (string.IsNullOrEmpty(iconName))
            {
                MessageBox.Show("Выберите иконку противника из списка справа!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return null;
            }

            if (!int.TryParse(BaseLifeTextBox.Text, out int baseLife) ||
                !TryParseNumber(LifeModifierTextBox.Text, out double lifeModifier) ||
                !int.TryParse(BaseGoldTextBox.Text, out int baseGold) ||
                !TryParseNumber(GoldModifierTextBox.Text, out double goldModifier) ||
                !TryParseNumber(SpawnChanceTextBox.Text, out double spawnChance))
            {
                MessageBox.Show("Проверьте числовые поля: здоровье и золото — целые числа, модификаторы и шанс — дробные.",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return null;
            }

            // создаём объект конкретного типа, а дальше работаем с ним как с CEnemyTemplate
            CEnemyTemplate template;
            switch (TypeComboBox.SelectedIndex)
            {
                case 1:
                    if (!TryParseNumber(ArmorTextBox.Text, out double armor))
                    {
                        MessageBox.Show("Введите броню числом!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return null;
                    }
                    template = new CArmoredEnemyTemplate { Armor = armor };
                    break;

                case 2:
                    if (!TryParseNumber(HealChanceTextBox.Text, out double healChance) ||
                        !TryParseNumber(HealPercentTextBox.Text, out double healPercent))
                    {
                        MessageBox.Show("Введите шанс и силу лечения числами!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return null;
                    }
                    template = new CHealingEnemyTemplate { HealChance = healChance, HealPercent = healPercent };
                    break;

                default:
                    template = new CNormalEnemyTemplate();
                    break;
            }

            // общие свойства есть у любого типа — они объявлены в базовом CEnemyTemplate
            template.Name = enemyName;
            template.IconName = iconName;
            template.BaseLife = baseLife;
            template.LifeModifier = lifeModifier;
            template.BaseGold = baseGold;
            template.GoldModifier = goldModifier;
            template.SpawnChance = spawnChance;
            return template;
        }

        // ---------- Кнопки списка ----------

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            CEnemyTemplate? template = ReadTemplateFromForm();
            if (template == null) return;

            enemyList.AddEnemy(template);
            UpdateEnemiesListWindow();
            ClearInputFields();
            StatusText.Text = $"Добавлен: {template.Name} ({template.TypeTitle()})";
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            int selectedIndex = EnemiesListBox.SelectedIndex;
            if (selectedIndex == -1)
            {
                MessageBox.Show("Выберите противника в списке слева!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            CEnemyTemplate? template = ReadTemplateFromForm();
            if (template == null) return;

            enemyList.EditEnemyByIndex(selectedIndex, template);
            UpdateEnemiesListWindow();
            ClearInputFields();
            StatusText.Text = $"Изменён: {template.Name}";
        }

        private void RemoveButton_Click(object sender, RoutedEventArgs e)
        {
            int selectedIndex = EnemiesListBox.SelectedIndex;
            if (selectedIndex == -1)
            {
                MessageBox.Show("Пожалуйста, выберите противника из списка для удаления!",
                                "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            enemyList.DeleteEnemyByIndex(selectedIndex);
            UpdateEnemiesListWindow();
            StatusText.Text = "Противник удалён";
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            EnemiesListBox.SelectedIndex = -1;
            ClearInputFields();
        }

        // ---------- Сохранение / загрузка ----------

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "JSON (*.json)|*.json",
                FileName = "enemies.json"
            };
            if (dialog.ShowDialog() != true) return;

            enemyList.SaveToJson(dialog.FileName);
            StatusText.Text = $"Сохранено противников: {enemyList.Count} → {dialog.FileName}";
        }

        private void LoadButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog { Filter = "JSON (*.json)|*.json" };
            if (dialog.ShowDialog() != true) return;

            try
            {
                enemyList.LoadFromJson(dialog.FileName);
                UpdateEnemiesListWindow();
                StatusText.Text = $"Загружено противников: {enemyList.Count}";
            }
            catch (Exception ex)
            {
                // например, NotSupportedException из конвертера, если тип неизвестен
                MessageBox.Show($"Не удалось загрузить файл:\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ---------- Заполнение окна ----------

        private void UpdateEnemiesListWindow()
        {
            EnemiesListBox.Items.Clear();
            foreach (string name in enemyList.GetListOfEnemyNames())
                EnemiesListBox.Items.Add(name);
        }

        private void EnemiesListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            CEnemyTemplate? enemy = enemyList.GetEnemyByIndex(EnemiesListBox.SelectedIndex);
            if (enemy == null) return;

            EnemyNameTextBox.Text = enemy.Name;
            IconNameTextBox.Text = enemy.IconName;
            BaseLifeTextBox.Text = enemy.BaseLife.ToString();
            LifeModifierTextBox.Text = enemy.LifeModifier.ToString();
            BaseGoldTextBox.Text = enemy.BaseGold.ToString();
            GoldModifierTextBox.Text = enemy.GoldModifier.ToString();
            SpawnChanceTextBox.Text = enemy.SpawnChance.ToString();

            // особые поля — в зависимости от настоящего типа объекта
            if (enemy is CArmoredEnemyTemplate armored)
            {
                TypeComboBox.SelectedIndex = 1;
                ArmorTextBox.Text = armored.Armor.ToString();
            }
            else if (enemy is CHealingEnemyTemplate healing)
            {
                TypeComboBox.SelectedIndex = 2;
                HealChanceTextBox.Text = healing.HealChance.ToString();
                HealPercentTextBox.Text = healing.HealPercent.ToString();
            }
            else
            {
                TypeComboBox.SelectedIndex = 0;
            }
        }

        private void ClearInputFields()
        {
            EnemyNameTextBox.Clear();
            IconNameTextBox.Clear();
            BaseLifeTextBox.Clear();
            LifeModifierTextBox.Clear();
            BaseGoldTextBox.Clear();
            GoldModifierTextBox.Clear();
            SpawnChanceTextBox.Clear();
            ArmorTextBox.Clear();
            HealChanceTextBox.Clear();
            HealPercentTextBox.Clear();
        }
    }
}
