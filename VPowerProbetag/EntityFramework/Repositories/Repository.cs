using Microsoft.EntityFrameworkCore;
using Radzen;
using System.Globalization;
using System.Linq.Expressions;
using VPowerProbetag.Models;
namespace VPowerProbetag.EntityFramework.Repositories
{

    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext Context;
        protected DbSet<T> Set => Context.Set<T>();

        public Repository(AppDbContext context) => Context = context;

        public virtual async Task<T?> GetByIdAsync(int id, CancellationToken ct = default) =>
            await Set.FindAsync([id], ct);

        public virtual Task<List<T>> GetAllAsync(CancellationToken ct = default) =>
            Set.AsNoTracking().ToListAsync(ct);

        public virtual Task<List<T>> WhereAsync(Expression<Func<T, bool>> filter, CancellationToken ct = default) =>
            Set.AsNoTracking().Where(filter).ToListAsync(ct);

        public virtual Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> filter, CancellationToken ct = default) =>
            Set.FirstOrDefaultAsync(filter, ct);

        public virtual Task<bool> AnyAsync(Expression<Func<T, bool>>? filter = null, CancellationToken ct = default) =>
            filter is null ? Set.AnyAsync(ct) : Set.AnyAsync(filter, ct);

        public virtual IQueryable<T> Query(bool tracking = false) =>
            tracking ? Set : Set.AsNoTracking();

        public virtual void Add(T entity) => Set.Add(entity);
        public virtual void AddRange(IEnumerable<T> entities) => Set.AddRange(entities);
        public virtual void Remove(T entity) => Set.Remove(entity);


        protected static async Task<LoadDataModel<TResult>> ToPagedAsync<TResult>(
            IQueryable<TResult> query,
            LoadDataArgs args,
            Func<IQueryable<TResult>, IOrderedQueryable<TResult>> defaultOrder,
            CancellationToken ct = default)
        {
            var filters = args.Filters?.ToList() ?? [];

            foreach (var filter in filters.Where(IsNumericContains<TResult>).ToList())
            {
                query = ApplyNumericContains(query, filter);
                filters.Remove(filter);
            }

            if (filters.Count > 0)
            {
                query = query.Where(
                    filters,
                    LogicalFilterOperator.And,
                    FilterCaseSensitivity.CaseInsensitive);
            }

            var count = await query.CountAsync(ct);

            query = args.Sorts?.Any() == true
                ? ApplySorts(query, args.Sorts)
                : defaultOrder(query);

            var items = await query
                .Skip(args.Skip ?? 0)
                .Take(args.Top ?? 50)
                .ToListAsync(ct);

            return new LoadDataModel<TResult>()
            {
                Count = count,
                ListData = items
            };
        }

        private static bool IsNumericContains<TResult>(FilterDescriptor filter) =>
            filter.FilterOperator == FilterOperator.Custom
            && filter.FilterValue is not null
            && typeof(TResult).GetProperty(filter.Property)?.PropertyType == typeof(int);

        /// <summary>"Enthält" auf Zahlen: Radzen kennt Contains nur für Texte, Zahlenspalten nutzen daher FilterOperator.Custom.</summary>
        private static IQueryable<TResult> ApplyNumericContains<TResult>(
            IQueryable<TResult> query,
            FilterDescriptor filter)
        {
            var search = Convert.ToString(filter.FilterValue, CultureInfo.InvariantCulture)!;

            var parameter = Expression.Parameter(typeof(TResult), "x");
            var text = Expression.Call(
                Expression.Property(parameter, filter.Property),
                nameof(int.ToString),
                Type.EmptyTypes);
            var contains = Expression.Call(
                text,
                nameof(string.Contains),
                Type.EmptyTypes,
                Expression.Constant(search));

            return query.Where(Expression.Lambda<Func<TResult, bool>>(contains, parameter));
        }

        private static IQueryable<TResult> ApplySorts<TResult>(
            IQueryable<TResult> query,
            IEnumerable<SortDescriptor> sorts)
        {
            var first = true;

            foreach (var sort in sorts)
            {
                if (string.IsNullOrEmpty(sort.Property))
                    continue;

                var parameter = Expression.Parameter(typeof(TResult), "x");
                Expression body = parameter;
                foreach (var member in sort.Property.Split('.'))
                    body = Expression.PropertyOrField(body, member);

                var lambda = Expression.Lambda(body, parameter);
                var descending = sort.SortOrder == SortOrder.Descending;

                var methodName = first
                    ? (descending ? nameof(Queryable.OrderByDescending) : nameof(Queryable.OrderBy))
                    : (descending ? nameof(Queryable.ThenByDescending) : nameof(Queryable.ThenBy));

                var call = Expression.Call(
                    typeof(Queryable),
                    methodName,
                    [typeof(TResult), body.Type],
                    query.Expression,
                    Expression.Quote(lambda));

                query = query.Provider.CreateQuery<TResult>(call);
                first = false;
            }

            return query;
        }
    }
}
