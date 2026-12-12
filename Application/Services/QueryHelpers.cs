using System.Collections.Concurrent;
using Microsoft.EntityFrameworkCore;

namespace Application.Services;

/// <summary>Include خودکار روابط لازم برای نگاشت یک DTO (cache شده). فیلدهای XxxName/Title/Number/Code ⇒ رابطه‌ی Xxx.</summary>
public static class QueryHelpers
{
    private static readonly ConcurrentDictionary<(Type, Type), string[]> Cache = new();
    private static readonly string[] NameSuffixes = { "FullName", "Name", "Title", "Number", "Code" };

    public static IQueryable<T> IncludeFromDto<T>(this IQueryable<T> q, Type dto) where T : class =>
        Cache.GetOrAdd((typeof(T), dto), k => Build(k.Item1, k.Item2)).Aggregate(q, (cur, p) => cur.Include(p));

    private static string[] Build(Type entity, Type dto)
    {
        var paths = new List<string>();
        Collect(dto, "", paths, new HashSet<Type>());
        if (paths.Contains("CreatedBy")) paths.Add("CreatedBy.People");
        if (paths.Contains("ModifiedBy")) paths.Add("ModifiedBy.People");
        return paths.Distinct().Where(p => IsValid(entity, p)).ToArray();
    }

    private static void Collect(Type dto, string prefix, List<string> paths, HashSet<Type> seen)
    {
        if (!seen.Add(dto)) return;
        string P(string n) => prefix.Length == 0 ? n : $"{prefix}.{n}";

        foreach (var p in dto.GetProperties())
        {
            if (prefix.Length > 0 && (p.Name.StartsWith("CreatedBy") || p.Name.StartsWith("ModifiedBy")))
                continue;

            if (TryElement(p.PropertyType, out var el))
            {
                paths.Add(P(p.Name));
                Collect(el, P(p.Name), paths, seen);
            }
            else if (p.Name != "Id" && p.Name.Length > 2 && p.Name.EndsWith("Id")
                     && (p.PropertyType == typeof(int) || p.PropertyType == typeof(int?)))
                paths.Add(P(p.Name[..^2]));
            else if (p.PropertyType == typeof(string))
                foreach (var sfx in NameSuffixes)
                    if (p.Name.Length > sfx.Length && p.Name.EndsWith(sfx))
                    { paths.Add(P(p.Name[..^sfx.Length])); break; }
        }
    }

    private static bool TryElement(Type t, out Type el)
    {
        el = null!;
        if (!t.IsGenericType) return false;
        var d = t.GetGenericTypeDefinition();
        if (d != typeof(List<>) && d != typeof(IEnumerable<>) && d != typeof(ICollection<>)) return false;
        el = t.GetGenericArguments()[0];
        return true;
    }

    private static bool IsValid(Type root, string path)
    {
        var cur = root;
        foreach (var part in path.Split('.'))
        {
            var prop = cur.GetProperty(part);
            if (prop == null) return false;
            var t = prop.PropertyType;
            if (TryElement(t, out var el)) cur = el;
            else if (t.IsClass && t != typeof(string) && !t.IsArray && !t.IsGenericType) cur = t;
            else return false;
        }
        return true;
    }
}
