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
using WpfApp1.DB.DAL;

namespace WpfApp1.Windows
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string login = loginTextBox.Text.Trim();
            string password = passwordBox.Password.Trim();

            string role = Utils.CheckLogin(login, password);

            if (role == null)
            {
                MessageBox.Show("Неверный логин или пароль!");
                return;
            }

            switch (role)
            {
                case "Администратор":
                    ViewManagerWindow viewManagerWindow1 = new ViewManagerWindow();
                    viewManagerWindow1.Show();                 
                    break;
                case "Менеджер проектов":
                    ViewManagerWindow viewManagerWindow2 = new ViewManagerWindow();
                    viewManagerWindow2.Show();
                    break;
                case "Клиент":
                    ViewUserWindow ViewUserWindow = new ViewUserWindow();
                    ViewUserWindow.Show();
                    break;
                default:
                    MessageBox.Show("Неизвестная роль");
                    return;
            }

            this.Close();
        }
    }
}
