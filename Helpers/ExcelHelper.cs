using System.Collections.Generic;
using System.IO;
using OfficeOpenXml;
using Podgotovka.Models;

namespace Podgotovka.Helpers
{
    public static class ExcelHelper
    {
        public static void ExportEmployees(IEnumerable<Employees> employees, string filePath)
        {
            using (var package = new ExcelPackage())
            {
                var sheet = package.Workbook.Worksheets.Add("Сотрудники");

                // Заголовки
                sheet.Cells[1, 1].Value = "ID";
                sheet.Cells[1, 2].Value = "Фамилия";
                sheet.Cells[1, 3].Value = "Имя";
                sheet.Cells[1, 4].Value = "Отчество";
                sheet.Cells[1, 5].Value = "Email";
                sheet.Cells[1, 6].Value = "Статус";
                sheet.Cells[1, 7].Value = "Специальность";
                sheet.Cells[1, 8].Value = "Логин";
                sheet.Cells[1, 9].Value = "Роль";

                int row = 2;
                foreach (var emp in employees)
                {
                    sheet.Cells[row, 1].Value = emp.EmployeeID;
                    sheet.Cells[row, 2].Value = emp.LastName;
                    sheet.Cells[row, 3].Value = emp.FirstName;
                    sheet.Cells[row, 4].Value = emp.MiddleName;
                    sheet.Cells[row, 5].Value = emp.Email;
                    sheet.Cells[row, 6].Value = emp.Statuses?.StatusName ?? "";
                    sheet.Cells[row, 7].Value = emp.Specialties?.SpecialtyName ?? "";
                    sheet.Cells[row, 8].Value = emp.Login;
                    sheet.Cells[row, 9].Value = emp.Roles?.RoleName ?? "";
                    row++;
                }

                sheet.Cells.AutoFitColumns();
                File.WriteAllBytes(filePath, package.GetAsByteArray());
            }
        }
    }
}