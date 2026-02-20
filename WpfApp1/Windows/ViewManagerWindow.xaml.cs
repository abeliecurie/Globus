using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfApp1.DB.DAL.DAO;
using WpfApp1.Windows.Mini;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace WpfApp1.Windows
{
    /// <summary>
    /// Interaction logic for ViewManagerWindow.xaml
    /// </summary>
    public partial class ViewManagerWindow : Window
    {
        public ViewManagerWindow()
        {
            InitializeComponent();
            LoadTariffs();
        }

        private void LoadTariffs()
        {
            TariffsPanel.Children.Clear();
            var tariffs = ServicesDAO.GetServices();

            string selectedCategory = CategoryComboBox.SelectedItem as string;
            if (!string.IsNullOrEmpty(selectedCategory) && selectedCategory != "Все")
                tariffs = tariffs.Where(t => t.ServiceName == selectedCategory).ToList();

            string search = SearchTextBox.Text?.Trim().ToLower();
            if (!string.IsNullOrEmpty(search))
                tariffs = tariffs.Where(t => t.ServiceName.ToLower().Contains(search)).ToList();

            foreach (var t in tariffs)
            {
                var card = new Border
                {
                    Style = (Style)FindResource("TariffCardStyle"),
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0F0F0F"))
                };

                var stack = new StackPanel { Orientation = Orientation.Vertical };

                // Выбор изображения в зависимости от типа услуги или ServiceName
                string imagePath;
                if (!string.IsNullOrEmpty(t.Image))
                {
                    imagePath = t.Image; // Если в базе хранится путь к картинке, используем его
                }
                else
                {
                    // Можно присвоить картинку в зависимости от типа услуги, например:
                    switch (t.TypeOfTeam)
                    {
                        case 1:
                            imagePath = "Images/aws_migration.png";
                            break;
                        case 2:
                            imagePath = "Images/cloud_service.png";
                            break;
                        // Добавьте другиеcase по необходимости
                        default:
                            imagePath = "Images/default_service.png";
                            break;
                    }
                }

                var img = new Image
                {
                    Width = 180,
                    Height = 100,
                    Margin = new Thickness(0, 0, 0, 5),
                    Source = new BitmapImage(new Uri(imagePath, UriKind.RelativeOrAbsolute))
                };
                stack.Children.Add(img);

                // Заголовок
                stack.Children.Add(new TextBlock
                {
                    Text = t.ServiceName,
                    FontSize = 14,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.White,
                    TextWrapping = TextWrapping.Wrap
                });

                // Корректные данные с правильными подписями
                stack.Children.Add(new TextBlock { Text = $"ID: {t.Id}", Foreground = Brushes.White, FontSize = 12 });
                stack.Children.Add(new TextBlock { Text = $"Область разработки: {t.DevelopmentArea}", Foreground = Brushes.White, FontSize = 12 });
                stack.Children.Add(new TextBlock { Text = $"Длительность (мес.): {t.Duration}", Foreground = Brushes.White, FontSize = 12 });
                stack.Children.Add(new TextBlock { Text = $"Дата начала: {t.StartDate:dd.MM.yyyy}", Foreground = Brushes.White, FontSize = 12 });
                stack.Children.Add(new TextBlock { Text = $"Стоимость: {t.Price:C}", Foreground = Brushes.White, FontSize = 12 });
                stack.Children.Add(new TextBlock { Text = $"Тип команды: {t.TypeOfTeam}", Foreground = Brushes.White, FontSize = 12 });
                stack.Children.Add(new TextBlock { Text = $"Вместимость команды: {t.TeamCapacity}", Foreground = Brushes.White, FontSize = 12 });
                stack.Children.Add(new TextBlock { Text = $"Доступные слоты: {t.AvailableSlots}", Foreground = Brushes.White, FontSize = 12 });

                card.Child = stack;
                TariffsPanel.Children.Add(card);
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e) => LoadTariffs();
        private void CategoryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadTariffs();

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            AddWindow addWindow = new AddWindow();
            addWindow.Show();   
            this.Close();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            Appeals appeal = new Appeals();
            appeal.Show();
            this.Close();
        }
    }
}
