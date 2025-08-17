using Microsoft.Data.SqlClient;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Drawing;
using System.IO;
using System.Windows.Media;
using static System.Net.Mime.MediaTypeNames;


namespace QuestPDFReportDemo.Reports
{
    public class MyReport : IDocument
    {
        private string connectionString = "Data Source=SAURABH\\SQLEXPRESS;Database=testDB;Integrated Security=True;Trust Server Certificate=True";
        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(QuestPDF.Helpers.Colors.White);
                page.DefaultTextStyle(x => x.FontSize(12));

                page.Header()
                    .Text("Sales Report with Chart")
                    .SemiBold().FontSize(20).FontColor(QuestPDF.Helpers.Colors.Blue.Medium);

                page.Content().Column(col =>
                {
                    col.Item().Text("Sales Table").Bold().FontSize(16);
                    col.Item().Table(table =>
                    {
                        var employees = GetEmployees();
                        Data(table, employees);
                    });

                    // Insert chart
                    col.Item().PaddingTop(20).Text("Sales Chart").Bold().FontSize(16);

                    byte[] chartImage = GenerateChart();
                    col.Item().Image(chartImage);
                });

                page.Footer()
                    .AlignCenter()
                    .Text(x =>
                    {
                        x.Span("Generated on: ").SemiBold();
                        x.Span(DateTime.Now.ToString("dd MMM yyyy"));
                    });
            });
        }

        private byte[] GenerateChart()
        {
            using (var bmp = new Bitmap(400, 300)) // chart size
            using (var g = Graphics.FromImage(bmp))
            using (var ms = new MemoryStream())
            {
                g.Clear(System.Drawing.Color.White);

                // Dummy data
                int[] sales = { 10, 25, 40, 20, 35 };
                string[] labels = { "Jan", "Feb", "Mar", "Apr", "May" };

                // Draw axis
                g.DrawLine(Pens.Black, 40, 250, 350, 250); // X-axis
                g.DrawLine(Pens.Black, 40, 50, 40, 250);  // Y-axis

                // Draw bars
                for (int i = 0; i < sales.Length; i++)
                {
                    int barHeight = sales[i] * 5; // scale
                    g.FillRectangle(System.Drawing.Brushes.Blue, 60 + i * 50, 250 - barHeight, 30, barHeight);
                    g.DrawString(labels[i], new System.Drawing.Font("Arial", 8), System.Drawing.Brushes.Black, 60 + i * 50, 255);
                }

                bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        private List<Employee> GetEmployees()
        {
            var employees = new List<Employee>();

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var query = "SELECT Emp_Id, Emp_Name, Email, City FROM [testDB].[dbo].[Employee]";
                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        employees.Add(new Employee
                        {
                            Emp_Id = reader.GetInt32(0),
                            Emp_Name = reader.GetString(1),
                            Email = reader.GetString(2),
                            City = reader.GetString(3)
                        });
                    }
                }
            }
            return employees;
        }
        private class Employee
        {
            public int Emp_Id { get; set; }
            public string? Emp_Name { get; set; }
            public string? Email { get; set; }
            public string? City { get; set; }
        }
        private void Data(TableDescriptor table, List<Employee> employees)
        {
            // Define columns
            table.ColumnsDefinition(columns =>
            {
                columns.ConstantColumn(50);   // ID
                columns.RelativeColumn();    // Name
                columns.RelativeColumn();    // Email
                columns.RelativeColumn();    // City
            });

            // Header row
            table.Header(header =>
            {
                header.Cell().Element(CellStyle).Text("ID").Bold();
                header.Cell().Element(CellStyle).Text("Name").Bold();
                header.Cell().Element(CellStyle).Text("Email").Bold();
                header.Cell().Element(CellStyle).Text("City").Bold();
            });

            // Data rows
            foreach (var employee in employees)
            {
                table.Cell().Element(CellStyle).Text(employee.Emp_Id.ToString());
                table.Cell().Element(CellStyle).Text(employee.Emp_Name);
                table.Cell().Element(CellStyle).Text(employee.Email);
                table.Cell().Element(CellStyle).Text(employee.City);
            }

            // Local function for styling cells
            IContainer CellStyle(IContainer container)
            {
                return container.Padding(5).Border(1).BorderColor(QuestPDF.Helpers.Colors.Grey.Lighten2);
            }
        }

    }
}