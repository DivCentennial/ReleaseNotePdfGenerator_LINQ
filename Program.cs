using System;
using System.Collections.Generic;

namespace ReleaseNotePdfGenerator_LINQ
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("╔═══════════════════════════════════════════════════════╗");
            Console.WriteLine("║     Release Note PDF Generator - LINQ Method          ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════╝");
            Console.WriteLine();

            // Configuration
            string templatePath = @"D:\BookMark Implementation\ReleaseNoteTemplate_LINQ.docx";
            string outputFolder = @"D:\BookMark Implementation\Output";

            // Check if template exists
            if (!System.IO.File.Exists(templatePath))
            {
                Console.WriteLine($"✗ ERROR: Template not found!");
                Console.WriteLine($"  Expected: {templatePath}");
                Console.WriteLine();
                Console.WriteLine("Please create the LINQ template first!");
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
                return;
            }

            // Create sample data
            var data = new ReleaseNoteData
            {
                ApplicationName = "PAL Voyage",
                Version = "3.0.1",
                ReleaseDate = DateTime.Now,

                RegisterFields = new List<RegisterField>
                {
                    new RegisterField { Name = "Client", Value = "Demo Shipping Ltd" },
                    new RegisterField { Name = "IMO Number", Value = "IMO1234567" },
                    new RegisterField { Name = "Vessel", Value = "MV Pacific Star" },
                    new RegisterField { Name = "Port", Value = "Singapore" },
                    new RegisterField { Name = "Crew Size", Value = "25" }
                },

                Enhancements = new List<Enhancement>
                {
                    new Enhancement
                    {
                        Header = "Improved Voyage Planning",
                        Description = "Enhanced route optimization with real-time weather data integration for safer and more efficient voyages."
                    },
                    new Enhancement
                    {
                        Header = "New Analytics Dashboard",
                        Description = "Customizable widgets and export options for better insights into vessel performance."
                    },
                    new Enhancement
                    {
                        Header = "Mobile App Integration",
                        Description = "Seamless synchronization with mobile applications for on-the-go access."
                    }
                },

                BugFixes = new List<BugFix>
                {
                    new BugFix
                    {
                        Header = "Fixed Port Schedule Sync Issue",
                        Description = "Resolved synchronization delay between port schedule updates and vessel ETAs."
                    },
                    new BugFix
                    {
                        Header = "Corrected Fuel Consumption Calculations",
                        Description = "Fixed rounding errors in fuel consumption reports affecting monthly summaries."
                    }
                }
            };

            Console.WriteLine("Sample Data:");
            Console.WriteLine($"  Application: {data.ApplicationName}");
            Console.WriteLine($"  Version: {data.Version}");
            Console.WriteLine($"  Release Date: {data.ReleaseDate:yyyy-MM-dd}");
            Console.WriteLine($"  Register Fields: {data.RegisterFields.Count}");
            Console.WriteLine($"  Enhancements: {data.Enhancements.Count}");
            Console.WriteLine($"  Bug Fixes: {data.BugFixes.Count}");
            Console.WriteLine();
            Console.WriteLine("──────────────────────────────────────────────────────");
            Console.WriteLine();

            try
            {
                // Generate PDF using LINQ
                var generator = new LinqPdfGenerator(templatePath, outputFolder);
                byte[] pdfBytes = generator.GeneratePdf(data);

                Console.WriteLine();
                Console.WriteLine("══════════════════════════════════════════════════════");
                Console.WriteLine("SUCCESS! PDF generated using LINQ Reporting Engine");
                Console.WriteLine("══════════════════════════════════════════════════════");
                Console.WriteLine();
                Console.WriteLine("Key Benefits:");
                Console.WriteLine("  ✓ No manual HTML building");
                Console.WriteLine("  ✓ Template-driven (business can edit)");
                Console.WriteLine("  ✓ Clean code (~20 lines)");
                Console.WriteLine("  ✓ LINQ queries in template");
                Console.WriteLine("  ✓ Graceful error handling");
                Console.WriteLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ ERROR: {ex.Message}");
                Console.WriteLine();
                Console.WriteLine(ex.StackTrace);
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}