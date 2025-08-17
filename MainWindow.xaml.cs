using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using QuestPDFReportDemo.Reports;
using System.IO;
using System.Windows;

namespace QuestPDFReportDemo
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            QuestPDF.Settings.License = LicenseType.Community;


            var report = new MyReport();
            byte[] pdfBytes = report.GeneratePdf();

            // Save to temp file
            string tempFile = Path.Combine(Path.GetTempPath(), "report.pdf");
            File.WriteAllBytes(tempFile, pdfBytes);

            // Show in WebView2
            pdfViewer.Source = new System.Uri(tempFile);

            //Loaded += MainWindow_Loaded;
            //// Create report instance
            //var report = new MyReport();
            //// Save to file
            //var path = Path.Combine(AppContext.BaseDirectory, "SalesReport.pdf");
            //report.GeneratePdf(path);
            //MessageBox.Show($"Report Generated at: {path}");
        }
        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await pdfViewer.EnsureCoreWebView2Async();

            var report = new MyReport();
            byte[] pdfBytes = report.GeneratePdf();

            // Save to temp file
            string tempFile = Path.Combine(Path.GetTempPath(), "report.pdf");
            File.WriteAllBytes(tempFile, pdfBytes);

            // Show in WebView2
            pdfViewer.Source = new System.Uri(tempFile);
        }
    }
}