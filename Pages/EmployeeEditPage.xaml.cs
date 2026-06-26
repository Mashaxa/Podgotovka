using Microsoft.Win32;
using Podgotovka.Models;
using System;
using System.Data.Entity;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Podgotovka.Pages
{
    public partial class EmployeeEditPage : Page
    {
        private Frame _mainFrame;
        private Employees _editingEmployee;
        private string _selectedPhotoPath = null;

        public EmployeeEditPage(Frame frame, Employees employee)
        {
            InitializeComponent();
            _mainFrame = frame;
            _editingEmployee = employee;
            if (employee == null) Title = "Добавление сотрудника";
            else Title = "Редактирование сотрудника";
            Loaded += EmployeeEditPage_Loaded;
        }

        private async void EmployeeEditPage_Loaded(object sender, RoutedEventArgs e)
        {
            using (var context = new AISModelEntities())
            {
                cbStatus.ItemsSource = await context.Statuses.ToListAsync();
                cbSpecialty.ItemsSource = await context.Specialties.ToListAsync();
                cbRole.ItemsSource = await context.Roles.ToListAsync();
            }

            if (_editingEmployee != null)
            {
                tbLastName.Text = _editingEmployee.LastName;
                tbFirstName.Text = _editingEmployee.FirstName;
                tbMiddleName.Text = _editingEmployee.MiddleName;
                tbEmail.Text = _editingEmployee.Email;
                cbStatus.SelectedValue = _editingEmployee.StatusID;
                cbSpecialty.SelectedValue = _editingEmployee.SpecialtyID;
                tbLogin.Text = _editingEmployee.Login;
                pbPassword.Password = _editingEmployee.Password;
                // ИСПРАВЛЕНО: свойство называется Role, а не RoleID
                cbRole.SelectedValue = _editingEmployee.Role;

                if (!string.IsNullOrEmpty(_editingEmployee.PhotoPath) && File.Exists(_editingEmployee.PhotoPath))
                {
                    _selectedPhotoPath = _editingEmployee.PhotoPath;
                    tbPhotoPath.Text = Path.GetFileName(_editingEmployee.PhotoPath);
                    imgPreview.Source = new BitmapImage(new Uri(_editingEmployee.PhotoPath));
                }
            }
        }

        private void SelectPhoto_Click(object sender, RoutedEventArgs e)
        {
            var openDialog = new OpenFileDialog
            {
                Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png",
                Title = "Выберите фото сотрудника"
            };
            if (openDialog.ShowDialog() == true)
            {
                _selectedPhotoPath = openDialog.FileName;
                tbPhotoPath.Text = Path.GetFileName(_selectedPhotoPath);
                imgPreview.Source = new BitmapImage(new Uri(_selectedPhotoPath));
            }
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbLastName.Text)) { tbError.Text = "Введите фамилию"; return; }
            if (string.IsNullOrWhiteSpace(tbFirstName.Text)) { tbError.Text = "Введите имя"; return; }
            if (string.IsNullOrWhiteSpace(tbEmail.Text)) { tbError.Text = "Введите email"; return; }
            if (cbStatus.SelectedItem == null) { tbError.Text = "Выберите статус"; return; }
            if (cbSpecialty.SelectedItem == null) { tbError.Text = "Выберите специальность"; return; }
            if (string.IsNullOrWhiteSpace(tbLogin.Text)) { tbError.Text = "Введите логин"; return; }
            if (string.IsNullOrWhiteSpace(pbPassword.Password)) { tbError.Text = "Введите пароль"; return; }
            if (cbRole.SelectedItem == null) { tbError.Text = "Выберите роль"; return; }

            int? editingId = _editingEmployee?.EmployeeID;

            using (var context = new AISModelEntities())
            {
                bool emailExists = await context.Employees.AnyAsync(emp =>
                    emp.Email == tbEmail.Text.Trim() &&
                    (editingId == null || emp.EmployeeID != editingId));
                if (emailExists) { tbError.Text = "Этот email уже используется"; return; }

                bool loginExists = await context.Employees.AnyAsync(emp =>
                    emp.Login == tbLogin.Text.Trim() &&
                    (editingId == null || emp.EmployeeID != editingId));
                if (loginExists) { tbError.Text = "Этот логин уже используется"; return; }
            }

            try
            {
                var employee = _editingEmployee ?? new Employees();

                employee.LastName = tbLastName.Text.Trim();
                employee.FirstName = tbFirstName.Text.Trim();
                employee.MiddleName = tbMiddleName.Text.Trim();
                employee.Email = tbEmail.Text.Trim();
                employee.StatusID = (int)cbStatus.SelectedValue;
                employee.SpecialtyID = (int)cbSpecialty.SelectedValue;
                employee.Login = tbLogin.Text.Trim();
                employee.Password = pbPassword.Password;
                employee.Role = (int)cbRole.SelectedValue;

                if (!string.IsNullOrEmpty(_selectedPhotoPath))
                {
                    string photosDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Photos");
                    if (!Directory.Exists(photosDir)) Directory.CreateDirectory(photosDir);

                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(_selectedPhotoPath);
                    string destPath = Path.Combine(photosDir, fileName);
                    File.Copy(_selectedPhotoPath, destPath, true);
                    employee.PhotoPath = destPath;
                }

                using (var context = new AISModelEntities())
                {
                    if (_editingEmployee == null)
                        context.Employees.Add(employee);
                    else
                    {
                        var existing = await context.Employees.FindAsync(employee.EmployeeID);
                        if (existing != null)
                        {
                            context.Entry(existing).CurrentValues.SetValues(employee);
                            existing.PhotoPath = employee.PhotoPath;
                        }
                    }
                    await context.SaveChangesAsync();
                }

                MessageBox.Show("Данные сохранены успешно!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                _mainFrame.Navigate(new EmployeesPage(_mainFrame));
            }
            catch (Exception ex)
            {
                tbError.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            _mainFrame.Navigate(new EmployeesPage(_mainFrame));
        }
    }
}