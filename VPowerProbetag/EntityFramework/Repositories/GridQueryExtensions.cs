using Microsoft.EntityFrameworkCore;
using Radzen;
using System.Globalization;
using System.Linq.Expressions;
using VPowerProbetag.Models;

namespace VPowerProbetag.EntityFramework.Repositories
{
    public static class GridQueryExtensions
    {
        private const int DefaultPageSize = 50;
        private const string IdProperty = "Id";

        public static async Task<LoadDataModel<T>> ToPagedAsync<T>(
            this IQueryable<T> query,
            LoadDataArgs args,
            string defaultSort,
            CancellationToken ct = default)
        {
            query = ApplyFilters(query, args.Filters);
            var count = await query.CountAsync(ct);

            var items = await ApplySorting(query, args.Sorts, defaultSort)
                .Skip(args.Skip ?? 0)
                .Take(args.Top ?? DefaultPageSize)
                .ToListAsync(ct);

            return new LoadDataModel<T> { Count = count, ListData = items };
        }

        private static IQueryable<T> ApplyFilters<T>(IQueryable<T> query, IEnumerable<FilterDescriptor>? filters)
        {
            var all = filters?.ToList() ?? [];
            var numeric = all.Where(IsNumericContains<T>).ToList();
            var others = all.Except(numeric).ToList();

            foreach (var filter in numeric)
                query = query.Where(NumericContains<T>(filter));

            return others.Count == 0
                ? query
                : query.Where(others, LogicalFilterOperator.And, FilterCaseSensitivity.CaseInsensitive);
        }

        private static IQueryable<T> ApplySorting<T>(IQueryable<T> query, IEnumerable<SortDescriptor>? sorts, string defaultSort)
        {
            var columns = (sorts ?? [])
                .Where(s => !string.IsNullOrEmpty(s.Property))
                .Select(s => (Name: s.Property, Descending: s.SortOrder == SortOrder.Descending))
                .ToList();

            if (columns.Count == 0)
                columns.Add((defaultSort, false));

            // Ohne eindeutige Reihenfolge können beim Blättern Zeilen doppelt erscheinen oder fehlen.
            if (columns.All(c => c.Name != IdProperty))
                columns.Add((IdProperty, false));

            for (var i = 0; i < columns.Count; i++)
                query = OrderBy(query, columns[i].Name, columns[i].Descending, isFirst: i == 0);

            return query;
        }

        /// <summary>Entspricht query.OrderBy(x => x.Property) mit einem erst zur Laufzeit bekannten Property.</summary>
        private static IQueryable<T> OrderBy<T>(IQueryable<T> query, string propertyName, bool descending, bool isFirst)
        {
            var method = (isFirst, descending) switch
            {
                (true, false) => nameof(Queryable.OrderBy),
                (true, true) => nameof(Queryable.OrderByDescending),
                (false, false) => nameof(Queryable.ThenBy),
                (false, true) => nameof(Queryable.ThenByDescending)
            };

            var parameter = Expression.Parameter(typeof(T), "x");
            var property = Expression.Property(parameter, propertyName);
            var keySelector = Expression.Lambda(property, parameter);

            var call = Expression.Call(
                typeof(Queryable), method, [typeof(T), property.Type], query.Expression, Expression.Quote(keySelector));

            return query.Provider.CreateQuery<T>(call);
        }

        /// <summary>"Enthält" auf Zahlen kennt Radzen nicht, Zahlenspalten nutzen dafür FilterOperator.Custom.</summary>
        private static bool IsNumericContains<T>(FilterDescriptor filter)
        {
            return filter.FilterOperator == FilterOperator.Custom
            && filter.FilterValue is not null
            && typeof(T).GetProperty(filter.Property)?.PropertyType == typeof(int);
        }

        /// <summary>Entspricht x => x.Property.ToString().Contains(Suchwert).</summary>
        private static Expression<Func<T, bool>> NumericContains<T>(FilterDescriptor filter)
        {
            var search = Convert.ToString(filter.FilterValue, CultureInfo.InvariantCulture)!;

            var parameter = Expression.Parameter(typeof(T), "x");
            var property = Expression.Property(parameter, filter.Property);
            var text = Expression.Call(property, nameof(int.ToString), Type.EmptyTypes);
            var contains = Expression.Call(text, nameof(string.Contains), Type.EmptyTypes, Expression.Constant(search));

            return Expression.Lambda<Func<T, bool>>(contains, parameter);
        }
    }
}
