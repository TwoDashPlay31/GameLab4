using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace EnemyEditor
{
    public partial class MainWindow : Window
    {
        CEnemyTemplateList enemyList = new CEnemyTemplateList();
        List<EnemyIcon> enemyIcons = new List<EnemyIcon>();

        string jsonPath = "enemies.json";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void SelectFolderButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFolderDialog dialog = new OpenFolderDialog()
            {
                Title = "Выберите папку с иконками противников",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
            };

           
            if (dialog.ShowDialog() == true)
            {
                
                string selectedPath = dialog.FolderName;

            
                LoadIconsFromFolder(selectedPath);
                DisplayIcons();
            }
        }

        private void LoadIconsFromFolder(string path)
        {
            string filter = "*.png";
            string[] files = Directory.GetFiles(path, filter); 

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
                    Height = 64, 
                    Width = 64,  
                    Margin = new Thickness(5),
                    ToolTip = icon.Name 
                };

                IconsListBox.Items.Add(img); 
            }
        }


        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            string enemyName = EnemyNameTextBox.Text.Trim();

            if (string.IsNullOrEmpty(enemyName))
            {
                MessageBox.Show("Введите имя противника!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string iconName = IconNameTextBox.Text.Trim();
            if (string.IsNullOrEmpty(iconName))
            {
                MessageBox.Show("Выберите иконку противника из списка справа!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(BaseLifeTextBox.Text, out int baseLife) ||
                !double.TryParse(LifeModifierTextBox.Text, out double lifeModifier) ||
                !int.TryParse(BaseGoldTextBox.Text, out int baseGold) ||
                !double.TryParse(GoldModifierTextBox.Text, out double goldModifier) ||
                !double.TryParse(SpawnChanceTextBox.Text, out double spawnChance))
            {
                MessageBox.Show("Пожалуйста, проверьте корректность числовых полей! Используйте цифры и правильный разделитель (запятую).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            enemyList.AddEnemy(enemyName, iconName, baseLife, lifeModifier, baseGold, goldModifier, spawnChance);

            UpdateEnemiesListWindow();
            
            ClearInputFields();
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
        }


        private void IconsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ListBox iconHolder = sender as ListBox;

            if (iconHolder != null && iconHolder.SelectedItem is Image selectedImage)
            {
                string iconName = System.IO.Path.GetFileName(selectedImage.Source.ToString());

                IconNameTextBox.Text = iconName;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {

            enemyList.SaveToJson(jsonPath);
        }

        private void LoadButton_Click(object sender, RoutedEventArgs e)
        {
            enemyList.LoadFromJson(jsonPath);
            UpdateEnemiesListWindow(); 
        }

        private void UpdateEnemiesListWindow()
        {
            EnemiesListBox.Items.Clear();

            List<string> names = enemyList.GetListOfEnemyNames();

            foreach (string name in names)
            {
                EnemiesListBox.Items.Add(name);
            }
        
        }
        

        private void AddEdit_Click(object sender, RoutedEventArgs e)
        {
            int selectedIndex = EnemiesListBox.SelectedIndex;

            if (selectedIndex != -1)
            {
                string enemyName = EnemyNameTextBox.Text.Trim();

                if (string.IsNullOrEmpty(enemyName))
                {
                    MessageBox.Show("Введите имя противника!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string iconName = IconNameTextBox.Text.Trim();
                if (string.IsNullOrEmpty(iconName))
                {
                    MessageBox.Show("Выберите иконку противника из списка справа!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!int.TryParse(BaseLifeTextBox.Text, out int baseLife) ||
                    !double.TryParse(LifeModifierTextBox.Text, out double lifeModifier) ||
                    !int.TryParse(BaseGoldTextBox.Text, out int baseGold) ||
                    !double.TryParse(GoldModifierTextBox.Text, out double goldModifier) ||
                    !double.TryParse(SpawnChanceTextBox.Text, out double spawnChance))
                {
                    MessageBox.Show("Пожалуйста, проверьте корректность числовых полей! Используйте цифры и правильный разделитель (запятую).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                CEnemyTemplate new_enemy = new CEnemyTemplate(enemyName, iconName, baseLife, lifeModifier, baseGold, goldModifier, spawnChance);
                enemyList.EditEnemyByIndex(selectedIndex, new_enemy);

                UpdateEnemiesListWindow();

                ClearInputFields();
            }

        }

        private void EnemiesListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int selectedIndex = EnemiesListBox.SelectedIndex;

            
            if (selectedIndex != -1)
            {
                
                CEnemyTemplate enemy = enemyList.GetEnemyByIndex(selectedIndex);

                if (enemy != null)
                {
                    
                    EnemyNameTextBox.Text = enemy.Name;
                    IconNameTextBox.Text = enemy.IconName;
                    BaseLifeTextBox.Text = enemy.BaseLife.ToString();
                    LifeModifierTextBox.Text = enemy.LifeModifier.ToString();
                    BaseGoldTextBox.Text = enemy.BaseGold.ToString();
                    GoldModifierTextBox.Text = enemy.GoldModifier.ToString();
                    SpawnChanceTextBox.Text = enemy.SpawnChance.ToString();
                }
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
        }

    }
}