using System.Collections;
using System.Linq.Expressions;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.Infrastructure;
using Kendo.Mvc.UI;
using Kendo.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Juice.Measurement;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.FileSystemGlobbing.Internal;

namespace HD.Station.Kendo.Queryable.Extensions
{
    public static class QueryExtensions
    {

        private static bool IsEntityFrameworkProvider(this IQueryProvider provider)
        {
            string fullName = provider.GetType().FullName;
            if (!(fullName == "System.Data.Objects.ELinq.ObjectQueryProvider") && !(fullName == "System.Data.Entity.Core.Objects.ELinq.ObjectQueryProvider") && !fullName.StartsWith("LinqKit.ExpandableQueryProvider") && !fullName.StartsWith("Microsoft.Data.Entity.Query.EntityQueryProvider"))
            {
                return fullName.StartsWith("System.Data.Entity.Internal.Linq");
            }

            return true;
        }

        public static IEnumerable Execute<TModel, TResult>(this IQueryable source, Func<TModel, TResult> selector)
        {
            if (source == null)
            {
                throw new ArgumentNullException("source");
            }

            Type elementType = source.ElementType;
            if (selector != null)
            {
                List<AggregateFunctionsGroup> list = new List<AggregateFunctionsGroup>();
                if (elementType == typeof(AggregateFunctionsGroup))
                {
                    foreach (AggregateFunctionsGroup item in source)
                    {
                        item.Items = Execute(item.Items.AsQueryable(), selector);
                        list.Add(item);
                    }

                    return list;
                }

                List<TResult> list2 = new List<TResult>();
                {
                    foreach (TModel item2 in source)
                    {
                        list2.Add(selector(item2));
                    }

                    return list2;
                }
            }

            IList list3 = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(elementType));
            foreach (object item3 in source)
            {
                list3.Add(item3);
            }

            return list3;
        }

        public static IQueryable<T> SelectField<T>(this IQueryable source, string fieldName)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (string.IsNullOrWhiteSpace(fieldName)) throw new ArgumentException("Field name must be provided", nameof(fieldName));

            // 1) Determine the element type of the source (e.g. YourEntity)
            var elementType = source.ElementType;

            var param = Expression.Parameter(elementType, "x");
            var body = Expression.Convert(
                Expression.PropertyOrField(param, fieldName),
                typeof(T)
            );
            var lambda = Expression.Lambda(body, param);

            // 3) create the MethodCallExpression for Queryable.Select<TSource, TResult>
            var selectCall = Expression.Call(
                typeof(System.Linq.Queryable),
                nameof(System.Linq.Queryable.Select),
                new[] { elementType, typeof(T) },
                source.Expression,
                Expression.Quote(lambda)
            );

            // 4) wrap it back into IQueryable<T>
            return source.Provider.CreateQuery<T>(selectCall);
        }

        public static DataSourceResult CreateDataSourceResult<TModel>(this IQueryable<TModel> queryable,
            DataSourceRequest request)
            => queryable.CreateDataSourceResult<TModel, TModel>(request, null, null);

        public static DataSourceResult CreateDataSourceResult<TModel, TResult>(this IQueryable<TModel> queryable,
            DataSourceRequest request, ModelStateDictionary? modelState,
            Func<TModel, TResult>? selector,
            IQueryable? queryable2 = null,
            ITimeTracker? timeTracker = default, ILogger? logger = default)
        {
            DataSourceResult dataSourceResult = new DataSourceResult();
            queryable2 ??= queryable;
            List<IFilterDescriptor> list = new List<IFilterDescriptor>();
            if (request.Filters != null)
            {
                list.AddRange(request.Filters.OfType<FilterDescriptor>()
                    .Select(fd => new CaseSensitiveFilterDescriptor(fd.Member, fd.Operator, fd.Value))
                    .Cast<IFilterDescriptor>());
            }

            if (list.Any())
            {
                queryable2 = queryable2.Where(list);
            }

            List<SortDescriptor> sort = new List<SortDescriptor>();
            if (request.Sorts != null)
            {
                sort.AddRange(request.Sorts);
            }

            List<SortDescriptor> temporarySortDescriptors = new List<SortDescriptor>();
            IList<GroupDescriptor> list2 = new List<GroupDescriptor>();
            if (request.Groups != null)
            {
                list2.AddRange(request.Groups);
            }

            List<AggregateDescriptor> aggregates = new List<AggregateDescriptor>();
            if (request.Aggregates != null)
            {
                aggregates.AddRange(request.Aggregates);
            }

            if (aggregates.Any() && !request.IncludeSubGroupCount)
            {
                IQueryable queryable3 = queryable2.AsQueryable();
                IQueryable source = queryable3;
                if (list.Any())
                {
                    source = queryable3.Where(list);
                }

                dataSourceResult.AggregateResults = source.Aggregate(aggregates.SelectMany((AggregateDescriptor a) => a.Aggregates));
                if (list2.Any() && aggregates.Any())
                {
                    list2.Each(delegate (GroupDescriptor g)
                    {
                        g.AggregateFunctions.AddRange(aggregates.SelectMany((AggregateDescriptor a) => a.Aggregates));
                    });
                }
            }

            if (!request.GroupPaging || !request.Groups.Any())
            {
                dataSourceResult.Total = queryable2.SelectField<Guid>("Id").Count();
                if (logger?.IsEnabled(LogLevel.Debug) ?? false)
                {
                    logger.LogDebug("Total count: {Count}", dataSourceResult.Total);
                    logger.LogDebug("Total count query: {Query}", queryable2.SelectField<Guid>("Id").ToQueryString());
                }
                timeTracker?.Checkpoint("TotalCount");
            }

            if (!sort.Any() && queryable.Provider.IsEntityFrameworkProvider())
            {
                SortDescriptor item = new SortDescriptor
                {
                    Member = "CreatedDate" //queryable.ElementType.FirstSortableProperty()
                };
                sort.Add(item);
                temporarySortDescriptors.Add(item);
            }

            if (list2.Any())
            {
                list2.Reverse().Each(delegate (GroupDescriptor groupDescriptor)
                {
                    SortDescriptor item2 = new SortDescriptor
                    {
                        Member = groupDescriptor.Member,
                        SortDirection = groupDescriptor.SortDirection
                    };
                    sort.Insert(0, item2);
                    temporarySortDescriptors.Add(item2);
                });
            }

            if (sort.Any())
            {
                queryable2 = queryable2.Sort(sort);
            }

            IQueryable notPagedData = queryable2;
            var idQueryable = queryable2.SelectField<Guid>("Id");
            if (!request.GroupPaging || !request.Groups.Any())
            {
                idQueryable = idQueryable.Skip((request.Page - 1) * request.PageSize).Take(request.PageSize);
            }
            else if (request.GroupPaging && !request.Groups.Any())
            {
                idQueryable = idQueryable.Skip(request.Skip).Take(request.Take);
            }

            if (list2.Any())
            {
                queryable2 = queryable2.GroupBy(notPagedData, list2, !request.GroupPaging);
                if (request.GroupPaging)
                {
                    dataSourceResult.Total = queryable2.Count();
                    timeTracker?.Checkpoint("TotalCount");
                    idQueryable = queryable2.SelectField<Guid>("Id").Skip(request.Skip).Take(request.Take);
                }
            }

            if (!request.IncludeSubGroupCount)
            {
                IQueryable resultQuery = queryable.Where(c => idQueryable.Contains(EF.Property<Guid>(c, "Id")));
                //if (sort.Any())
                //{
                //    resultQuery = resultQuery.Sort(sort);
                //}
                dataSourceResult.Data = resultQuery.Execute(selector);
                if (logger?.IsEnabled(LogLevel.Debug) ?? false)
                {
                    logger.LogDebug("Data query: {Query}", resultQuery.ToQueryString());
                }
                timeTracker?.Checkpoint("Execute get data");
            }

            if (modelState != null && !modelState.IsValid)
            {
                dataSourceResult.Errors = modelState.SerializeErrors();
            }

            temporarySortDescriptors.Each(delegate (SortDescriptor sortDescriptor)
            {
                sort.Remove(sortDescriptor);
            });
            return dataSourceResult;
        }

        public static IQueryable<Guid> CreateIdQuery<TModel>(this IQueryable<TModel> queryable, DataSourceRequest request)
        {
            IQueryable queryable2 = queryable;
            List<IFilterDescriptor> list = new List<IFilterDescriptor>();
            if (request.Filters != null)
            {
                list.AddRange(request.Filters);
            }

            if (list.Any())
            {
                queryable2 = queryable2.Where(list);
            }

            List<SortDescriptor> sort = new List<SortDescriptor>();
            if (request.Sorts != null)
            {
                sort.AddRange(request.Sorts);
            }

            List<SortDescriptor> temporarySortDescriptors = new List<SortDescriptor>();
            IList<GroupDescriptor> list2 = new List<GroupDescriptor>();
            if (request.Groups != null)
            {
                list2.AddRange(request.Groups);
            }

            List<AggregateDescriptor> aggregates = new List<AggregateDescriptor>();
            if (request.Aggregates != null)
            {
                aggregates.AddRange(request.Aggregates);
            }

            if (!sort.Any() && queryable.Provider.IsEntityFrameworkProvider())
            {
                SortDescriptor item = new SortDescriptor
                {
                    Member = "CreatedDate" //queryable.ElementType.FirstSortableProperty()
                };
                sort.Add(item);
                temporarySortDescriptors.Add(item);
            }

            if (list2.Any())
            {
                list2.Reverse().Each(delegate (GroupDescriptor groupDescriptor)
                {
                    SortDescriptor item2 = new SortDescriptor
                    {
                        Member = groupDescriptor.Member,
                        SortDirection = groupDescriptor.SortDirection
                    };
                    sort.Insert(0, item2);
                    temporarySortDescriptors.Add(item2);
                });
            }

            if (sort.Any())
            {
                queryable2 = queryable2.Sort(sort);
            }

            IQueryable notPagedData = queryable2;
            var idQueryable = queryable2.SelectField<Guid>("Id");
            if (!request.GroupPaging || !request.Groups.Any())
            {
                idQueryable = idQueryable.Skip(request.Page - 1).Take(request.PageSize);
            }
            else if (request.GroupPaging && !request.Groups.Any())
            {
                idQueryable = idQueryable.Skip(request.Skip).Take(request.Take);
            }

            if (list2.Any())
            {
                queryable2 = queryable2.GroupBy(notPagedData, list2, !request.GroupPaging);
                if (request.GroupPaging)
                {
                    idQueryable = queryable2.SelectField<Guid>("Id").Skip(request.Skip).Take(request.Take);
                }
            }
            return idQueryable;
        }
    }

    public class CaseSensitiveFilterDescriptor : FilterDescriptor
    {
        public CaseSensitiveFilterDescriptor() { }
        public CaseSensitiveFilterDescriptor(string member, FilterOperator op, object value)
          : base(member, op, value) { }

        protected override Expression CreateFilterExpression(ParameterExpression instance)
        {
            // for Equals or Contains, skip the ToLower() calls
            if (Operator == FilterOperator.IsEqualTo ||
                Operator == FilterOperator.Contains)
            {
                var member = Expression.Property(instance, Member);

                var efFunctions = Expression.Property(
                    null,
                    typeof(EF).GetProperty(nameof(EF.Functions))!);
                var likeMethod = typeof(DbFunctionsExtensions)
                    .GetMethod(
                      nameof(DbFunctionsExtensions.Like),
                      new[] {
                        typeof(DbFunctions),
                        typeof(string),
                        typeof(string)
                      }
                    )!;
                var value = (Value?.ToString() ?? string.Empty).Replace(' ', '%');
                var pattern = Expression.Constant($"%{value}%");
                var escapeChar = Expression.Constant("\0");

                return Operator == FilterOperator.IsEqualTo
                    ? Expression.Equal(member, pattern)
                    : Expression.Call(
                        instance: null,
                        method: likeMethod,
                        arguments: new Expression[]{
                            efFunctions,
                            member,
                            pattern
                        }
                    );
            }
            // fallback for all other operators
            return base.CreateFilterExpression(instance);
        }
    }

    public class TracingDataSourceResult : DataSourceResult
    {
        public string? TimeTracing { get; set; }
    }
}
