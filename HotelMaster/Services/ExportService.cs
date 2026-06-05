using System;
using System.IO;
using System.Windows.Forms;
using ClosedXML.Excel;
using Xceed.Document.NET;
using Xceed.Words.NET;
using HotelMaster.Models;

namespace HotelMaster.Services
{
    public static class ExportService
    {
        // ==========================================
        // 1. ЭКСПОРТ В EXCEL (Любой DataGridView)
        // ==========================================
        public static void ExportGridToExcel(DataGridView grid, string defaultFileName)
        {
            if (grid.Rows.Count == 0)
            {
                MessageBox.Show("Немає даних для експорту.", "Експорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx", FileName = defaultFileName })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (XLWorkbook workbook = new XLWorkbook())
                        {
                            var worksheet = workbook.Worksheets.Add("Звіт");

                            // Экспортируем заголовки колонок
                            for (int i = 0; i < grid.Columns.Count; i++)
                            {
                                worksheet.Cell(1, i + 1).Value = grid.Columns[i].HeaderText;
                                worksheet.Cell(1, i + 1).Style.Font.Bold = true;
                                worksheet.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
                            }

                            // Экспортируем данные
                            for (int i = 0; i < grid.Rows.Count; i++)
                            {
                                for (int j = 0; j < grid.Columns.Count; j++)
                                {
                                    var cellValue = grid.Rows[i].Cells[j].Value?.ToString();
                                    worksheet.Cell(i + 2, j + 1).Value = cellValue;
                                }
                            }

                            worksheet.Columns().AdjustToContents(); // Автоширина колонок
                            workbook.SaveAs(sfd.FileName);
                        }
                        MessageBox.Show("Дані успішно експортовано!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Помилка експорту: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // ==========================================
        // 2. ГЕНЕРАЦИЯ КВИТАНЦИИ WORD (.docx)
        // ==========================================
        public static void GenerateReceipt(Booking booking, Guest guest, Room room)
        {
            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Word Document|*.docx", FileName = $"Квитанція_{guest.FullName}_{DateTime.Now:ddMMyyyy}.docx" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (DocX document = DocX.Create(sfd.FileName))
                        {
                            // Заголовок
                            var title = document.InsertParagraph("Готель «Hotel Master»").Bold().FontSize(20).Alignment = Alignment.center;
                            document.InsertParagraph("Офіційна квитанція про проживання\n").FontSize(14).Alignment = Alignment.center;

                            // Информация о госте
                            document.InsertParagraph($"Гість: {guest.FullName}");
                            document.InsertParagraph($"Телефон: {guest.Phone}");
                            document.InsertParagraph($"Паспорт: {guest.PassportData}\n");

                            // Информация о бронировании
                            document.InsertParagraph($"Номер: {room.RoomNumber}");
                            document.InsertParagraph($"Дата заїзду: {booking.CheckInDate:dd.MM.yyyy}");
                            document.InsertParagraph($"Дата виїзду: {booking.CheckOutDate:dd.MM.yyyy}");
                            document.InsertParagraph($"Кількість ночей: {booking.Nights}\n");

                            // Финансы
                            var total = document.InsertParagraph($"До сплати: {booking.TotalAmount} грн").Bold().FontSize(14);

                            document.InsertParagraph("\nДякуємо, що обрали наш готель!").Italic().Alignment = Alignment.center;
                            document.InsertParagraph($"\nДата формування: {DateTime.Now:dd.MM.yyyy HH:mm}");

                            document.Save();
                        }
                        MessageBox.Show("Квитанцію успішно створено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Помилка створення квитанції: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}