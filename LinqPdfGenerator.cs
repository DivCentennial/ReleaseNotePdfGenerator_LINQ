using Aspose.Words;
using Aspose.Words.Reporting;
using System;
using System.IO;

namespace ReleaseNotePdfGenerator_LINQ
{
    public class LinqPdfGenerator
    {
        private readonly string _templatePath;
        private readonly string _outputFolder;

        public LinqPdfGenerator(string templatePath, string outputFolder)
        {
            _templatePath = templatePath;
            _outputFolder = outputFolder;

            // Create output folder if doesn't exist
            Directory.CreateDirectory(_outputFolder);
        }

        public byte[] GeneratePdf(ReleaseNoteData data)
        {
            Console.WriteLine("Loading LINQ template...");

            // Load Word template with LINQ tags
            Document doc = new Document(_templatePath);

            Console.WriteLine("Creating LINQ Reporting Engine...");

            // Create reporting engine
            ReportingEngine engine = new ReportingEngine();

            // Configure options
            engine.Options = ReportBuildOptions.AllowMissingMembers  // Graceful handling
                           | ReportBuildOptions.RemoveEmptyParagraphs; // Clean output

            Console.WriteLine("Building report (all data populated automatically)...");

            // Build report - ONE LINE!
            engine.BuildReport(doc, data, "data");

            Console.WriteLine("Saving PDF...");

            // Save as PDF
            string pdfFileName = $"{data.ApplicationName}_{data.Version}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            string pdfPath = Path.Combine(_outputFolder, pdfFileName);
            doc.Save(pdfPath);

            // Read and return
            byte[] pdfBytes = File.ReadAllBytes(pdfPath);

            Console.WriteLine($"✓ PDF generated: {pdfFileName}");
            Console.WriteLine($"✓ Saved to: {pdfPath}");
            Console.WriteLine($"✓ Size: {pdfBytes.Length:N0} bytes");

            return pdfBytes;
        }
    }
}