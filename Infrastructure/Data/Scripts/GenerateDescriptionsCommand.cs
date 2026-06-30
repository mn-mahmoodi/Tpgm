using System;
using System.IO;
using System.Reflection;

namespace Infrastructure.Scripts
{
    /// <summary>
    /// Console command to generate Extended Properties script
    /// Run this to create SQL script for adding descriptions to database
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Generating Extended Properties Script...");
            Console.WriteLine();

            try
            {
                // Load the Core assembly
                var coreAssembly = Assembly.Load("Core");
                
                // Generate script
                var outputPath = Path.Combine(
                    Directory.GetCurrentDirectory(), 
                    "..", 
                    "Infrastructure", 
                    "Scripts", 
                    "AddExtendedProperties.sql"
                );
                
                var script = ExtendedPropertiesGenerator.GenerateScript(coreAssembly, outputPath);
                
                Console.WriteLine($"✅ Script generated successfully!");
                Console.WriteLine($"📄 Location: {outputPath}");
                Console.WriteLine();
                Console.WriteLine("Next steps:");
                Console.WriteLine("1. Review the generated SQL script");
                Console.WriteLine("2. Update the database name in the script");
                Console.WriteLine("3. Run the script against your database");
                Console.WriteLine();
                Console.WriteLine("Preview (first 500 characters):");
                Console.WriteLine(script.Substring(0, Math.Min(500, script.Length)));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}

