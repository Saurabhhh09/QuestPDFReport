using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using QuestPDF.Helpers;
using Microsoft.Data.SqlClient;


namespace QuestPDFReportDemo.Reports
{
    public class MyReport : IDocument
    {
        private string connectionString = "Data Source=SAURABH\\SQLEXPRESS;Database=testDB;Integrated Security=True;Trust Server Certificate=True";
        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                // Page setup
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(12));

                // Header
                page.Header()
                    .Text("Sales Report")
                    .SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);

                // Content
                page.Content()
                    .Table(table =>
                    {
                        var employees = GetEmployees();  // fetch data
                        Data(table, employees);         // build table with data
                    });

                // Footer
                page.Footer()
                    .AlignCenter()
                    .Text(x =>
                    {
                        x.Span("Generated on: ").SemiBold();
                        x.Span(DateTime.Now.ToString("dd MMM yyyy"));
                    });
            });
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
                return container.Padding(5).Border(1).BorderColor(Colors.Grey.Lighten2);
            }
        }

    }
}