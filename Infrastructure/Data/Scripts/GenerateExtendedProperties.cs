using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Infrastructure.Scripts
{
    /// <summary>
    /// Generates SQL script to add Extended Properties (descriptions) to database tables and columns
    /// </summary>
    public class ExtendedPropertiesGenerator
    {
        public static string GenerateScript(Assembly assembly, string outputPath = null)
        {
            var sb = new StringBuilder();
            
            sb.AppendLine("-- =====================================================");
            sb.AppendLine("-- Extended Properties (Field Descriptions)");
            sb.AppendLine($"-- Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine("-- This script adds descriptions to tables and columns");
            sb.AppendLine("-- =====================================================");
            sb.AppendLine();
            sb.AppendLine("USE [YourDatabaseName]; -- Replace with actual database name");
            sb.AppendLine("GO");
            sb.AppendLine();

            // Get all entity types
            var entityTypes = assembly.GetTypes()
                .Where(t => t.Namespace != null && 
                           t.Namespace.Contains("Core.Entities") && 
                           t.IsClass && 
                           !t.IsAbstract &&
                           t.Name != "BaseEntity")
                .OrderBy(t => t.Name);

            foreach (var entityType in entityTypes)
            {
                var tableName = GetTableName(entityType);
                
                sb.AppendLine($"-- ====== {entityType.Name} ======");
                sb.AppendLine();
                
                // Add table description
                var tableDescription = GetTypeDescription(entityType);
                if (!string.IsNullOrEmpty(tableDescription))
                {
                    sb.AppendLine(GenerateTableDescriptionSql(tableName, tableDescription));
                    sb.AppendLine();
                }

                // Add column descriptions
                var properties = entityType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => !p.PropertyType.IsGenericType || 
                               !p.PropertyType.GetGenericTypeDefinition().Name.StartsWith("ICollection"))
                    .OrderBy(p => p.Name);

                foreach (var property in properties)
                {
                    var description = GetPropertyDescription(property);
                    if (!string.IsNullOrEmpty(description))
                    {
                        var columnName = property.Name;
                        sb.AppendLine(GenerateColumnDescriptionSql(tableName, columnName, description));
                    }
                }
                
                sb.AppendLine();
            }

            sb.AppendLine("PRINT '✅ Extended properties added successfully!';");
            sb.AppendLine("GO");

            var script = sb.ToString();
            
            // Optionally save to file
            if (!string.IsNullOrEmpty(outputPath))
            {
                File.WriteAllText(outputPath, script);
                Console.WriteLine($"Script saved to: {outputPath}");
            }

            return script;
        }

        private static string GetTableName(Type type)
        {
            // Simplified - you might want to check for [Table] attribute
            var name = type.Name;
            
            // Remove "Entity" suffix if present
            if (name.EndsWith("Entity"))
                name = name.Substring(0, name.Length - 6);
            
            // Pluralize (simple approach)
            return Pluralize(name);
        }

        private static string Pluralize(string name)
        {
            // Simple pluralization - you might want a more robust solution
            if (name.EndsWith("y"))
                return name.Substring(0, name.Length - 1) + "ies";
            if (name.EndsWith("s"))
                return name;
            if (name.EndsWith("Status"))
                return name + "es";
            return name + "s";
        }

        private static string GetTypeDescription(Type type)
        {
            var descAttr = type.GetCustomAttribute<DescriptionAttribute>();
            if (descAttr != null)
                return descAttr.Description;

            // Try XML documentation comments (requires XML doc file)
            var xmlDocs = GetXmlDocumentation(type);
            if (!string.IsNullOrEmpty(xmlDocs))
                return xmlDocs;

            return null;
        }

        private static string GetPropertyDescription(PropertyInfo property)
        {
            var descAttr = property.GetCustomAttribute<DescriptionAttribute>();
            if (descAttr != null)
                return descAttr.Description;

            var displayAttr = property.GetCustomAttribute<System.ComponentModel.DataAnnotations.DisplayAttribute>();
            if (displayAttr?.Description != null)
                return displayAttr.Description;

            return null;
        }

        private static string GetXmlDocumentation(Type type)
        {
            // This would require XML documentation file parsing
            // Simplified for now - could be enhanced
            return null;
        }

        private static string GenerateTableDescriptionSql(string tableName, string description)
        {
            description = description.Replace("'", "''"); // Escape single quotes
            
            return $@"EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'{description}', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = '{tableName}';";
        }

        private static string GenerateColumnDescriptionSql(string tableName, string columnName, string description)
        {
            description = description.Replace("'", "''"); // Escape single quotes
            
            return $@"EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'{description}', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = '{tableName}',
    @level2type = N'COLUMN', @level2name = '{columnName}';";
        }
    }
}

