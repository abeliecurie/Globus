using System;
using System.Windows;
using WpfApp1.DB.Models; // обязательно подключите namespace с классом Applications

namespace WpfApp1.Windows
{
    public partial class AddWindow : Window
    {
        public Applications NewApplication { get; private set; }

        public AddWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // Попытка создать объект Applications с введёнными данными
            try
            {
                NewApplication = new Applications
                {
                    ClientName = ClientNameTextBox.Text.Trim(),
                    IdService = int.Parse(ServiceIdTextBox.Text),
                    IdUser = int.Parse(UserIdTextBox.Text),
                    NumberOfRequiredSpecialists = int.Parse(SpecialistsCountTextBox.Text),
                    Cost = int.Parse(CostTextBox.Text),
                    Description = DescriptionTextBox.Text.Trim(),
                    ApplicationDate = DateTime.Now,
                    ApplicationStatus = "new" // статус по умолчанию
                };

                // Можно тут добавить сохранение в базу или передать объект дальше

                // Закрываем окно с результатом DialogResult = true
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка в заполнении полей:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}