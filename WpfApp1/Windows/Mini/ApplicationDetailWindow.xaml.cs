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
using WpfApp1.DB.Models;

namespace WpfApp1.Windows.Mini
{
    /// <summary>
    /// Interaction logic for ApplicationDetailWindow.xaml
    /// </summary>
    public partial class ApplicationDetailWindow : Window
    {
        private Applications currentApplication;

        public ApplicationDetailWindow(Applications application)
        {
            InitializeComponent();
            currentApplication = application;
            LoadApplicationDetails();
        }

        private void LoadApplicationDetails()
        {
            ClientNameText.Text = currentApplication.ClientName;
            DateText.Text = currentApplication.ApplicationDate.ToString("dd.MM.yyyy");
            CostText.Text = currentApplication.Cost.ToString("C");
            DescriptionText.Text = currentApplication.Description;

            foreach (ComboBoxItem item in StatusComboBox.Items)
            {
                if ((string)item.Content == currentApplication.ApplicationStatus)
                {
                    StatusComboBox.SelectedItem = item;
                    break;
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (StatusComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                string newStatus = selectedItem.Content as string;
                if (newStatus != currentApplication.ApplicationStatus)
                {
                    currentApplication.ApplicationStatus = newStatus;
                    StatusChanged?.Invoke(this, currentApplication);
                }
            }
            this.Close();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        public event EventHandler<Applications> StatusChanged;  // событие обновления статуса
    }
}