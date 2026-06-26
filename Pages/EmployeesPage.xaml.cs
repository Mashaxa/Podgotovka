using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using Podgotovka.Helpers;
using Podgotovka.Models;

namespace Podgotovka.Pages
{
    public partial class EmployeesPage : Page
    {
        private Frame _mainFrame;
        private List<Employees> _allEmployees;

        public EmployeesPage(Frame frame)
        {
            InitializeComponent();
            _mainFrame = frame;
            Loaded += EmployeesPage_Loaded;
        }

        private async void EmployeesPage_Loaded(object sender, RoutedEventArgs e)
        {
            var user = UserSession.CurrentUser;
            if (user != null)
            {
                tbUserInfo.Text = $"{user.LastName} {user.FirstName} {user.MiddleName} ({user.Roles?.RoleName})";
                tbGreeting.Text = GetGreeting(user.LastName + " " + user.FirstName);
            }

            using (var context = new AISModelEntities())
            {
                cbFilterStatus.ItemsSource = await context.Statuses.ToListAsync();
                cbFilterStatus.DisplayMemberPath = "StatusName";
                cbFilterStatus.SelectedValuePath = "StatusID";
                cbFilterStatus.SelectedItem = null;

                cbFilterSpecialty.ItemsSource = await context.Specialties.ToListAsync();
                cbFilterSpecialty.DisplayMemberPath = "SpecialtyName";
                cbFilterSpecialty.SelectedValuePath = "SpecialtyID";
                cbFilterSpecialty.SelectedItem = null;
            }

            await LoadEmployees();
        }

        private async Task LoadEmployees()
        {
            using (var context = new AISModelEntities())
            {
                var query = context.Employees
                    .Include("Statuses")
                    .Include("Specialties")
                    .Include("Roles")
                    .AsQueryable();

                if (!string.IsNullOrEmpty(tbSearch.Text))
                {
                    string search = tbSearch.Text.Trim();
                    query = query.Where(e =>
                        e.LastName.Contains(search) ||
                        e.FirstName.Contains(search) ||
                        (e.MiddleName != null && e.MiddleName.Contains(search)));
                }

                if (cbFilterStatus.SelectedItem != null)
                {
                    int statusId = (int)cbFilterStatus.SelectedValue;
                    query = query.Where(e => e.StatusID == statusId);
                }

                if (cbFilterSpecialty.SelectedItem != null)
                {
                    int specId = (int)cbFilterSpecialty.SelectedValue;
                    query = query.Where(e => e.SpecialtyID == specId);
                }

                if (cbSort.SelectedIndex == 0) query = query.OrderBy(e => e.LastName);
                else if (cbSort.SelectedIndex == 1) query = query.OrderByDescending(e => e.LastName);
                else if (cbSort.SelectedIndex == 2) query = query.OrderBy(e => e.FirstName);
                else if (cbSort.SelectedIndex == 3) query = query.OrderByDescending(e => e.FirstName);
                else query = query.OrderBy(e => e.LastName);

                _allEmployees = await query.ToListAsync();
                dgEmployees.ItemsSource = _allEmployees;
                tbNoResults.Visibility = _allEmployees.Any() ? Visibility.Collapsed : Visibility.Visible;
            }
        }
        private string GetGreeting(string fullName)
        {
            var hour = DateTime.Now.Hour;
            string timeOfDay;
            if (hour >= 8 && hour < 12) timeOfDay = "Доброе утро";
            else if (hour >= 12 && hour < 18) timeOfDay = "Добрый день";
            else if (hour >= 18 && hour < 20) timeOfDay = "Добрый вечер";
            else timeOfDay = "Здравствуйте";
            return $"{timeOfDay}, {fullName}!";
        }

        private async void Search_TextChanged(object sender, TextChangedEventArgs e) => await LoadEmployees();
        private async void Filter_SelectionChanged(object sender, SelectionChangedEventArgs e) => await LoadEmployees();
        private async void Sort_SelectionChanged(object sender, SelectionChangedEventArgs e) => await LoadEmployees();

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            UserSession.CurrentUser = null;
            _mainFrame.Navigate(new LoginPage(_mainFrame));
        }
        private void AddEmployee_Click(object sender, RoutedEventArgs e)
        {
            _mainFrame.Navigate(new EmployeeEditPage(_mainFrame, null));
        }
        private void EditEmployee_Click(object sender, RoutedEventArgs e)
        {
            var employee = (sender as Button)?.Tag as Employees;
            if (employee != null) _mainFrame.Navigate(new EmployeeEditPage(_mainFrame, employee));
        }

        private async void DeleteEmployee_Click(object sender, RoutedEventArgs e)
        {
            var employee = (sender as Button)?.Tag as Employees;
            if (employee == null) return;

            if (MessageBox.Show($"Удалить сотрудника {employee.LastName} {employee.FirstName}?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                using (var context = new AISModelEntities())
                {
                    var emp = await context.Employees.FindAsync(employee.EmployeeID);
                    if (emp != null)
                    {
                        context.Employees.Remove(emp);
                        await context.SaveChangesAsync();
                        await LoadEmployees();
                    }
                }
            }
        }

        private async void ExportToExcel_Click(object sender, RoutedEventArgs e)
        {
            var saveDialog = new SaveFileDialog
            {
                Filter = "Excel файлы (*.xlsx)|*.xlsx",
                FileName = $"Сотрудники_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
            };
            if (saveDialog.ShowDialog() == true)
            {
                try
                {
                    var employees = dgEmployees.ItemsSource as List<Employees>;
                    if (employees != null && employees.Any())
                    {
                        ExcelHelper.ExportEmployees(employees, saveDialog.FileName);
                        MessageBox.Show("Экспорт выполнен успешно!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                        MessageBox.Show("Нет данных для экспорта", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}