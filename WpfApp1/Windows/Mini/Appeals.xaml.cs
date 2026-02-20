using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using WpfApp1.DB.Models;

namespace WpfApp1.Windows.Mini
{
    /// <summary>
    /// Interaction logic for Appeals.xaml
    /// </summary>
    public partial class Appeals : Window
    {
        private List<Applications> allApplications;
        private ICollectionView applicationsView;

        public Appeals()
        {
            InitializeComponent();

            LoadApplications();

            SetupCollectionView();
        }

        private void LoadApplications()
        {
            var dao = new ApplicationDAO(); // ваш DAO класс
            allApplications = dao.GetApplications(); // метод должен возвращать список Applications
        }

        private void SetupCollectionView()
        {
            applicationsView = CollectionViewSource.GetDefaultView(allApplications);
            // По умолчанию сортируем по дате
            applicationsView.SortDescriptions.Clear();
            applicationsView.SortDescriptions.Add(new SortDescription(nameof(Applications.ApplicationDate), ListSortDirection.Descending));

            ApplicationsDataGrid.ItemsSource = applicationsView;
        }

        private void FilterApplications()
        {
            string searchText = (SearchTextBox.Text ?? "").ToLower();

            string selectedStatus = "";
            if (StatusFilterComboBox.SelectedItem is ComboBoxItem comboBoxItem)
            {
                selectedStatus = comboBoxItem.Content?.ToString().ToLower() ?? "";
            }

            //applicationsView.Refresh();
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            FilterApplications();
            //applicationsView.Refresh();
        }

        private void StatusFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterApplications();
            ///applicationsView.Refresh();
        }

        private void ResetFiltersButton_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Text = "";
            StatusFilterComboBox.SelectedIndex = 0; // Все
        }

        // Двойной клик по заявке — открыть детали
        private void ApplicationsDataGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (ApplicationsDataGrid.SelectedItem is Applications selectedApp)
            {
                var detailWindow = new ApplicationDetailWindow(selectedApp);
                detailWindow.StatusChanged += DetailWindow_StatusChanged;
                detailWindow.ShowDialog();
            }
        }

        // После изменения статуса обновим основной список
        private void DetailWindow_StatusChanged(object sender, Applications updatedApp)
        {
            var app = allApplications.FirstOrDefault(a => a.IdApplication == updatedApp.IdApplication);
            if (app != null)
            {
                app.ApplicationStatus = updatedApp.ApplicationStatus;
                applicationsView.Refresh();
            }
        }
    }
}

