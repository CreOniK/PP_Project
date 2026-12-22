using Microsoft.Office.Interop.Excel;
using Microsoft.Win32;
using PP_Project.AppData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace PP_Project.AppData
{
    public static class ExcelExportHelper
    {
        public static void ExportAssemblyLogs(IEnumerable<AssemblyLog> logs)
        {
            if (logs == null || !logs.Any())
            {
                MessageBox.Show("Нет данных для экспорта!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Используем ПОЛНОЕ имя, чтобы избежать конфликта с System.Windows.Application
                var excelApp = new Microsoft.Office.Interop.Excel.Application();
                excelApp.Visible = false;
                excelApp.DisplayAlerts = false;

                Workbook workbook = excelApp.Workbooks.Add();
                Worksheet worksheet = workbook.Worksheets[1];
                worksheet.Name = "Журнал сборки";

                worksheet.Cells[1, 1] = "Журнал сборки котлов";
                worksheet.Cells[1, 1].Font.Bold = true;
                worksheet.Cells[1, 1].Font.Size = 16;
                worksheet.Range["A1:J1"].Merge();

                string[] headers = { "Котёл", "Статус котла", "Операция", "Норма (ч)", "Факт (ч)", "Дата/время", "Брак", "Описание дефекта", "Создано", "Изменено" };
                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cells[2, i + 1] = headers[i];
                    worksheet.Cells[2, i + 1].Font.Bold = true;
                    worksheet.Cells[2, i + 1].Interior.ColorIndex = 15;
                }

                int row = 3;
                foreach (var log in logs)
                {
                    worksheet.Cells[row, 1] = log.Boilers?.SerialNumber ?? "";
                    worksheet.Cells[row, 2] = log.CurrentStatus ?? "";
                    worksheet.Cells[row, 3] = log.OperationName ?? "";
                    worksheet.Cells[row, 4] = log.StandardHours?.ToString() ?? "";
                    worksheet.Cells[row, 5] = log.ActualHours.ToString();
                    worksheet.Cells[row, 6] = log.ActualDateTime.ToString("dd.MM.yyyy HH:mm");
                    worksheet.Cells[row, 7] = log.IsDefect ? "Да" : "Нет";
                    worksheet.Cells[row, 8] = log.DefectDescription ?? "";
                    worksheet.Cells[row, 9] = log.CreatedAt.ToString("dd.MM.yyyy HH:mm");
                    worksheet.Cells[row, 10] = log.UpdatedAt?.ToString("dd.MM.yyyy HH:mm") ?? "";
                    row++;
                }

                Range tableRange = worksheet.Range[worksheet.Cells[2, 1], worksheet.Cells[row - 1, 10]];
                tableRange.Borders.LineStyle = XlLineStyle.xlContinuous;
                tableRange.Borders.Weight = XlBorderWeight.xlThin;

                worksheet.UsedRange.EntireColumn.AutoFit();
                SaveFile(workbook, "Журнал_сборки");

                workbook.Close(false);
                excelApp.Quit();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public static void ExportComponents(IEnumerable<Components> components)
        {
            if (components == null || !components.Any())
            {
                MessageBox.Show("Нет данных для экспорта!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var excelApp = new Microsoft.Office.Interop.Excel.Application();
                excelApp.Visible = false;
                excelApp.DisplayAlerts = false;

                Workbook workbook = excelApp.Workbooks.Add();
                Worksheet worksheet = workbook.Worksheets[1];
                worksheet.Name = "Компоненты";

                worksheet.Cells[1, 1] = "Компоненты";
                worksheet.Cells[1, 1].Font.Bold = true;
                worksheet.Cells[1, 1].Font.Size = 16;
                worksheet.Range["A1:F1"].Merge();

                string[] headers = { "Артикул", "Наименование", "Тип", "Ед. изм.", "Остаток", "Склад" };
                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cells[2, i + 1] = headers[i];
                    worksheet.Cells[2, i + 1].Font.Bold = true;
                    worksheet.Cells[2, i + 1].Interior.ColorIndex = 15;
                }

                int row = 3;
                foreach (var comp in components)
                {
                    worksheet.Cells[row, 1] = comp.PartNumber ?? "";
                    worksheet.Cells[row, 2] = comp.ComponentName ?? "";
                    worksheet.Cells[row, 3] = comp.ComponentType ?? "";
                    worksheet.Cells[row, 4] = comp.Unit ?? "";
                    worksheet.Cells[row, 5] = comp.CurrentStock.ToString();
                    worksheet.Cells[row, 6] = comp.Warehouses?.WarehouseName ?? "";
                    row++;
                }

                Range tableRange = worksheet.Range[worksheet.Cells[2, 1], worksheet.Cells[row - 1, 6]];
                tableRange.Borders.LineStyle = XlLineStyle.xlContinuous;
                tableRange.Borders.Weight = XlBorderWeight.xlThin;

                worksheet.UsedRange.EntireColumn.AutoFit();
                SaveFile(workbook, "Компоненты");

                workbook.Close(false);
                excelApp.Quit();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public static void ExportBoilersWithComponents(IEnumerable<Boilers> boilers)
        {
            if (boilers == null || !boilers.Any())
            {
                MessageBox.Show("Нет данных для экспорта!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var excelApp = new Microsoft.Office.Interop.Excel.Application();
                excelApp.Visible = false;
                excelApp.DisplayAlerts = false;

                Workbook workbook = excelApp.Workbooks.Add();
                Worksheet worksheet = workbook.Worksheets[1];
                worksheet.Name = "Котлы и компоненты";

                int currentRow = 1;

                foreach (var boiler in boilers)
                {
                    string dateStr = boiler.StartDate.ToString("dd.MM.yyyy");
                    string boilerHeader = $"Котёл: {boiler.SerialNumber} (Модель: {boiler.BoilerModels?.ModelName ?? "не указана"}, Дата запуска: {dateStr})";

                    worksheet.Cells[currentRow, 1] = boilerHeader;
                    worksheet.Cells[currentRow, 1].Font.Bold = true;
                    worksheet.Cells[currentRow, 1].Font.Size = 14;
                    worksheet.Range[worksheet.Cells[currentRow, 1], worksheet.Cells[currentRow, 5]].Merge();
                    currentRow++;

                    string[] headers = { "Компонент", "Необходимо", "Израсходовано", "Ед. изм.", "Остаток на складе" };
                    for (int i = 0; i < headers.Length; i++)
                    {
                        worksheet.Cells[currentRow, i + 1] = headers[i];
                        worksheet.Cells[currentRow, i + 1].Font.Bold = true;
                        worksheet.Cells[currentRow, i + 1].Interior.ColorIndex = 15;
                    }
                    currentRow++;

                    var components = Connect.context.BoilerComponents
                        .Include("Components")
                        .Where(bc => bc.ID_Boiler == boiler.ID_Boiler)
                        .ToList();

                    if (!components.Any())
                    {
                        worksheet.Cells[currentRow, 1] = "Нет компонентов";
                        worksheet.Cells[currentRow, 1].Font.Italic = true;
                        currentRow++;
                    }
                    else
                    {
                        foreach (var bc in components)
                        {
                            worksheet.Cells[currentRow, 1] = bc.Components?.ComponentName ?? "";
                            worksheet.Cells[currentRow, 2] = bc.RequiredQuantity.ToString();
                            worksheet.Cells[currentRow, 3] = bc.ActualUsed.ToString();
                            worksheet.Cells[currentRow, 4] = bc.Components?.Unit ?? "";
                            worksheet.Cells[currentRow, 5] = bc.Components?.CurrentStock.ToString() ?? "";
                            currentRow++;
                        }
                    }

                    if (components.Any())
                    {
                        int startRow = currentRow - components.Count();
                        Range tableRange = worksheet.Range[worksheet.Cells[startRow, 1], worksheet.Cells[currentRow - 1, 5]];
                        tableRange.Borders.LineStyle = XlLineStyle.xlContinuous;
                        tableRange.Borders.Weight = XlBorderWeight.xlThin;
                    }
                    else
                    {
                        Range tableRange = worksheet.Range[worksheet.Cells[currentRow - 1, 1], worksheet.Cells[currentRow - 1, 5]];
                        tableRange.Borders.LineStyle = XlLineStyle.xlContinuous;
                        tableRange.Borders.Weight = XlBorderWeight.xlThin;
                    }

                    currentRow++;
                }

                worksheet.UsedRange.EntireColumn.AutoFit();
                worksheet.Columns[1].ColumnWidth = Math.Max(worksheet.Columns[1].ColumnWidth, 35);

                SaveFile(workbook, "Котлы_с_компонентами");

                workbook.Close(false);
                excelApp.Quit();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static void SaveFile(Workbook workbook, string defaultFileName)
        {
            var saveFileDialog = new SaveFileDialog
            {
                Title = "Сохранить Excel файл",
                Filter = "Excel файлы (*.xlsx)|*.xlsx|Excel файлы (*.xls)|*.xls",
                FileName = $"{defaultFileName}_{DateTime.Now:yyyyMMdd_HHmmss}"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                workbook.SaveAs(saveFileDialog.FileName);
                MessageBox.Show($"Данные экспортированы в файл:\n{saveFileDialog.FileName}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}