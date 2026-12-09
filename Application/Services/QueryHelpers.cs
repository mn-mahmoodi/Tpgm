using System.Collections.Concurrent;
using Microsoft.EntityFrameworkCore;

namespace Application.Services;

public static class QueryHelpers
{
    private static readonly ConcurrentDictionary<(Type, Type), string[]> Cache = new();

    public static IQueryable<T> IncludeFromDto<T>(this IQueryable<T> q, Type dto) where T : class =>
        Cache.GetOrAdd((typeof(T), dto), k => Build(k.Item1, k.Item2))
             .Aggregate(q, (cur, p) => cur.Include(p));

    private static string[] Build(Type entity, Type dto)
    {
        var paths = new List<string>();
        Collect(dto, "", paths, new HashSet<Type>());
        foreach (var p in dto.GetProperties()
            .Where(p => p.Name != "Id" && p.Name.EndsWith("Id") && p.Name.Length > 2
                        && (p.PropertyType == typeof(int) || p.PropertyType == typeof(int?))))
            paths.Add(p.Name[..^2]);
        if (paths.Contains("CreatedBy")) paths.Add("CreatedBy.People");
        return paths.Distinct().Where(p => IsValid(entity, p)).ToArray();
    }

    private static void Collect(Type dto, string prefix, List<string> paths, HashSet<Type> seen)
    {
        if (!seen.Add(dto)) return;
        foreach (var p in dto.GetProperties())
        {
            if (!TryElement(p.PropertyType, out var el)) continue;
            var path = prefix.Length == 0 ? p.Name : $"{prefix}.{p.Name}";
            paths.Add(path);
            Collect(el, path, paths, seen);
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
