using System.Collections.Concurrent;
using System.Reflection;
using Application.Interfaces.Common;
using Core.Enums;

namespace Application.Helpers
{
    public static class EnumNameFiller
    {
        private static readonly ConcurrentDictionary<Type, (PropertyInfo Enum, PropertyInfo Name)[]> Cache = new();

        public static void Fill(object dest, IEnumLabelProvider labels)
        {
            foreach (var (e, n) in Cache.GetOrAdd(dest.GetType(), Build))
                if (n.GetValue(dest) == null && e.GetValue(dest) is Enum v)
                    n.SetValue(dest, labels.GetTitle(v));
        }

        private static (PropertyInfo, PropertyInfo)[] Build(Type t) =>
            t.GetProperties()
             .Where(p => p.CanWrite && p.PropertyType == typeof(string)
                         && p.Name.EndsWith("Name") && p.Name.Length > 4)
             .Select(p => (Enum: t.GetProperty(p.Name[..^4]), Name: p))
             .Where(x => x.Enum != null
                         && (Nullable.GetUnderlyingType(x.Enum.PropertyType) ?? x.Enum.PropertyType).IsEnum)
             .Select(x => (x.Enum!, x.Name)).ToArray();
    }
}