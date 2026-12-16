using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;
using System.Reflection;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using DMS.Application.Common.Models;
using DMS.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace DMS.Application.Common.Extensions;

/// <summary>
/// Reflection-built search / sort / filter / paging used by the generic list query so
/// every entity gets the same querying surface without hand-written LINQ per module.
/// </summary>
public static class QueryableExtensions
{
    private static readonly ConcurrentDictionary<Type, PropertyInfo[]> SearchableCache = new();

    private static readonly MethodInfo LikeMethod = typeof(DbFunctionsExtensions).GetMethod(
        nameof(DbFunctionsExtensions.Like),
        new[] { typeof(DbFunctions), typeof(string), typeof(string) })!;

    public static IQueryable<T> ApplySearch<T>(this IQueryable<T> source, string? term)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return source;
        }

        var properties = SearchableCache.GetOrAdd(typeof(T), static type => type
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.PropertyType == typeof(string)
                        && p.CanRead
                        && p.GetIndexParameters().Length == 0
                        && p.GetCustomAttribute<NotMappedAttribute>() is null)
            .ToArray());

        if (properties.Length == 0)
        {
            return source;
        }

        var parameter = Expression.Parameter(typeof(T), "e");
        var pattern = Expression.Constant($"%{term.Trim()}%", typeof(string));
        var functions = Expression.Property(null, typeof(EF), nameof(EF.Functions));

        Expression? predicate = null;
        foreach (var property in properties)
        {
            var like = Expression.Call(LikeMethod, functions, Expression.Property(parameter, property), pattern);
            predicate = predicate is null ? like : Expression.OrElse(predicate, like);
        }

        return source.Where(Expression.Lambda<Func<T, bool>>(predicate!, parameter));
    }

    public static IQueryable<T> ApplyFilters<T>(this IQueryable<T> source, IDictionary<string, string?>? filters)
    {
        if (filters is null || filters.Count == 0)
        {
            return source;
        }

        foreach (var (key, rawValue) in filters)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                continue;
            }

            var property = typeof(T).GetProperty(key, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (property is null || property.GetCustomAttribute<NotMappedAttribute>() is not null)
            {
                continue;
            }

            var parameter = Expression.Parameter(typeof(T), "e");
            var member = Expression.Property(parameter, property);

            if (string.IsNullOrWhiteSpace(rawValue) || rawValue.Equals("null", StringComparison.OrdinalIgnoreCase))
            {
                if (!property.PropertyType.IsValueType || Nullable.GetUnderlyingType(property.PropertyType) is not null)
                {
                    var isNull = Expression.Equal(member, Expression.Constant(null, property.PropertyType));
                    source = source.Where(Expression.Lambda<Func<T, bool>>(isNull, parameter));
                }

                continue;
            }

            if (!TryConvert(rawValue!, property.PropertyType, out var typedValue))
            {
                continue;
            }

            var comparison = Expression.Equal(member, Expression.Constant(typedValue, property.PropertyType));
            source = source.Where(Expression.Lambda<Func<T, bool>>(comparison, parameter));
        }

        return source;
    }

    public static IQueryable<T> ApplyOrdering<T>(this IQueryable<T> source, string? sortBy, bool descending)
    {
        var property = ResolveSortProperty<T>(sortBy);
        if (property is null)
        {
            return source;
        }

        var parameter = Expression.Parameter(typeof(T), "e");
        var selector = Expression.Lambda(Expression.Property(parameter, property), parameter);
        var method = descending ? nameof(Queryable.OrderByDescending) : nameof(Queryable.OrderBy);

        var call = Expression.Call(
            typeof(Queryable),
            method,
            new[] { typeof(T), property.PropertyType },
            source.Expression,
            Expression.Quote(selector));

        return source.Provider.CreateQuery<T>(call);
    }

    public static IQueryable<T> ApplyAuditWindow<T>(this IQueryable<T> source, DateTime? from, DateTime? to)
        where T : BaseEntity
    {
        if (from.HasValue)
        {
            source = source.Where(e => e.CreatedDateTime >= from.Value);
        }

        if (to.HasValue)
        {
            var inclusiveEnd = to.Value.Date.AddDays(1);
            source = source.Where(e => e.CreatedDateTime < inclusiveEnd);
        }

        return source;
    }

    public static async Task<PagedResult<TDto>> ToPagedResultAsync<TEntity, TDto>(
        this IQueryable<TEntity> source,
        IConfigurationProvider mapperConfiguration,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var totalCount = await source.CountAsync(cancellationToken);

        var items = await source
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ProjectTo<TDto>(mapperConfiguration)
            .ToListAsync(cancellationToken);

        return new PagedResult<TDto>(items, page, pageSize, totalCount);
    }

    private static PropertyInfo? ResolveSortProperty<T>(string? sortBy)
    {
        if (!string.IsNullOrWhiteSpace(sortBy))
        {
            var requested = typeof(T).GetProperty(sortBy, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (requested is not null
                && requested.GetIndexParameters().Length == 0
                && requested.GetCustomAttribute<NotMappedAttribute>() is null
                && IsSortable(requested.PropertyType))
            {
                return requested;
            }
        }

        return typeof(T).GetProperty(nameof(BaseEntity.CreatedDateTime))
               ?? typeof(T).GetProperty(nameof(BaseEntity.Id));
    }

    private static bool IsSortable(Type type)
    {
        var underlying = Nullable.GetUnderlyingType(type) ?? type;
        return underlying.IsPrimitive
               || underlying.IsEnum
               || underlying == typeof(string)
               || underlying == typeof(decimal)
               || underlying == typeof(DateTime)
               || underlying == typeof(DateTimeOffset)
               || underlying == typeof(Guid);
    }

    private static bool TryConvert(string raw, Type targetType, out object? value)
    {
        value = null;
        var type = Nullable.GetUnderlyingType(targetType) ?? targetType;

        try
        {
            if (type == typeof(string))
            {
                value = raw;
            }
            else if (type == typeof(Guid))
            {
                value = Guid.Parse(raw);
            }
            else if (type.IsEnum)
            {
                value = int.TryParse(raw, out var numeric)
                    ? Enum.ToObject(type, numeric)
                    : Enum.Parse(type, raw, ignoreCase: true);
            }
            else if (type == typeof(DateTime))
            {
                value = DateTime.Parse(raw);
            }
            else if (type == typeof(bool))
            {
                value = bool.Parse(raw);
            }
            else
            {
                value = Convert.ChangeType(raw, type);
            }

            return true;
        }
        catch (Exception ex) when (ex is FormatException or ArgumentException or OverflowException or InvalidCastException)
        {
            return false;
        }
    }
}
