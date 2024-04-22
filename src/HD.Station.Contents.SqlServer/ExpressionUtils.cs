using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using HD.Station.Contents.Data;
using HD.Station.Contents.SqlServer;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace HD.Station.Contents
{
    public static partial class ExpressionUtils
    {
        public static Expression<Func<T, bool>> BuildPredicate<T>(string propertyName, string comparison, object value)
        {
            var parameter = Expression.Parameter(typeof(T));
            var body = BuildPredicateExpression(propertyName, comparison, value, parameter);
            return Expression.Lambda<Func<T, bool>>(body, parameter);
        }

        public static Expression BuildPredicateExpression(string propertyName, string comparison, object value, ParameterExpression parameter)
        {
            var left = propertyName.Split('.').Aggregate((Expression)parameter, Expression.Property);
            return MakeComparison(left, comparison, value);
        }

        private static Expression MakeComparison(Expression left, string comparison, object value)
        {
            switch (comparison)
            {
                case "equal":
                case "==":
                    return MakeBinary(ExpressionType.Equal, left, value);
                case "!=":
                    return MakeBinary(ExpressionType.NotEqual, left, value);
                case ">":
                    return MakeBinary(ExpressionType.GreaterThan, left, value);
                case ">=":
                    return MakeBinary(ExpressionType.GreaterThanOrEqual, left, value);
                case "<":
                    return MakeBinary(ExpressionType.LessThan, left, value);
                case "<=":
                    return MakeBinary(ExpressionType.LessThanOrEqual, left, value);
                case "contains":
                case "startsWith":
                case "endsWith":
                    return MakeSearch(left, value?.ToString());
                default:
                    throw new NotSupportedException($"Invalid comparison operator '{comparison}'.");
            }
        }

        private static Expression MakeString(Expression source)
        {
            return source.Type == typeof(string) ? source : Expression.Call(source, "ToString", Type.EmptyTypes);
        }

        private static Expression MakeBinary(ExpressionType type, Expression left, object value)
        {
            object typedValue = value;
            string stringValue = value?.ToString();
            if (left.Type != typeof(string))
            {
                if (string.IsNullOrEmpty(stringValue))
                {
                    typedValue = null;
                    if (Nullable.GetUnderlyingType(left.Type) == null)
                        left = Expression.Convert(left, typeof(Nullable<>).MakeGenericType(left.Type));
                }
                else
                {
                    var valueType = Nullable.GetUnderlyingType(left.Type) ?? left.Type;
                    typedValue = valueType.IsEnum ? Enum.Parse(valueType, stringValue) :
                        valueType == typeof(Guid) ? Guid.Parse(stringValue) :
                        Convert.ChangeType(value, valueType);
                }
            }
            var right = Expression.Constant(typedValue, left.Type);
            return Expression.MakeBinary(type, left, right);
        }

        private static Expression MakeJsonFilter(Expression itemParameter, Expression jsonProperty, string jsonPath, string value, bool exactly)
        {
            var jsonValue = typeof(ContentDbFunctions).GetMethod(nameof(ContentDbFunctions.JsonValue),
                new Type[] { typeof(string), typeof(string) });

            var left = Expression.Call(
                null,
                jsonValue,
                jsonProperty,
                Expression.Constant(jsonPath)
                );

            if (exactly)
            {
                return MakeComparison(left, "equal", value);
            }
            else
            {
                return MakeSearch(left, value);
            }
        }

        private static Expression MakeJsonFilter(Expression itemParameter, string jsonProperty, string jsonPath, string value, bool exactly)
            => MakeJsonFilter(itemParameter, jsonProperty.Split('.').Aggregate((Expression)itemParameter, Expression.Property), jsonPath, value, exactly);

        private static Expression MakeSearch(Expression left, string searchTerm)
        {
            searchTerm = $"%{searchTerm.Replace(' ', '%')}%";//"%" + searchTerm + "%";
            var functions = Expression.Property(null, typeof(EF).GetProperty(nameof(EF.Functions)));
            var like = typeof(DbFunctionsExtensions).GetMethod(nameof(DbFunctionsExtensions.Like), new Type[] { functions.Type, typeof(string), typeof(string) });

            return Expression.Call(
                       null,
                       like,
                       functions,
                       left,
                       Expression.Constant(searchTerm));
        }

        public static IQueryable<T> Search<T>(
            this IQueryable<T> source,
            string propertyName, string searchTerm)
        {
            if (string.IsNullOrEmpty(propertyName) || string.IsNullOrEmpty(searchTerm))
            {
                return source;
            }

            /// Verify property exists recursive
            Type t = typeof(T);
            foreach (var name in propertyName.Split('.'))
            {
                if (t.GetProperty(name) == null)
                {
                    return source;
                }
                t = t.GetProperty(name).PropertyType;
            }

            var itemParameter = Expression.Parameter(typeof(T));

            var left = propertyName.Split('.').Aggregate((Expression)itemParameter, Expression.Property);

            //var itemParameter2 = Expression.Parameter(typeof(ContentEpisode));
            //var left1 = propertyName.Split('.').Aggregate((Expression)itemParameter2, Expression.Property);
            //var left2 = ContentDbFunctions.JsonValue(ContentEpisode.SerializedProperties, $"lax $.{propertyName}");

            var body = MakeSearch(left, searchTerm);

            var lambda = Expression.Lambda<Func<T, bool>>(body, itemParameter);
            return source.Where(lambda);
        }

        public static IQueryable<T> WhereJsonRules<T>(this IQueryable<T> source, string json) {
            var parser = new JsonExpressionParser();
            var expression = parser.ParseExpressionOf<T>(JsonConvert.DeserializeObject<JObject>(json));
            
            return source.Where(expression);
        }

        public static IQueryable<T> WhereJson<T>(this IQueryable<T> source,
                Expression<Func<T, string>> jsonPropertySelector, string path, string value, bool exactly)
        {
            var parameter = Expression.Parameter(typeof(T));

            var props = new List<string>();
            var expression = ((MemberExpression)jsonPropertySelector.Body);
            while (true)
            {
                props.Insert(0, expression.Member.Name);
                if(expression.Expression is MemberExpression member)
                {
                    expression = member;
                }
                else
                {
                    break;
                }
            }


            var property = props.Aggregate((Expression)parameter, Expression.Property);

            var body = MakeJsonFilter(parameter, property, path, value, exactly);
            var lambda = Expression.Lambda<Func<T, bool>>(body, parameter);

            return source.Where(lambda);
        }

        public static IQueryable<T> WhereJson<T>(this IQueryable<T> source, string jsonProperty, string path, string value, bool exactly)
        {
            var parameter = Expression.Parameter(typeof(T));
            var body = MakeJsonFilter(parameter, jsonProperty, path, value, exactly);
            var lambda = Expression.Lambda<Func<T, bool>>(body, parameter);

            return source.Where(lambda);
        }

        
    }

    public class JsonExpressionParser
    {
        private const string StringStr = "string";

        private readonly string BooleanStr = nameof(Boolean).ToLower();
        private readonly string Number = nameof(Number).ToLower();
        private readonly string In = nameof(In).ToLower();
        private readonly string And = nameof(And).ToLower();

        private readonly MethodInfo MethodContains = typeof(Enumerable).GetMethods(
                        BindingFlags.Static | BindingFlags.Public)
                        .Single(m => m.Name == nameof(Enumerable.Contains)
                            && m.GetParameters().Length == 2);

        private delegate Expression Binder(Expression left, Expression right);

        private Expression ParseTree<T>(
            JToken condition,
            ParameterExpression parameterExpression)
        {
            Expression left = null;
            var gate = condition[nameof(condition)].ToString();

            JToken rules = condition[nameof(rules)];

            Binder binder = gate == And ? (Binder)Expression.AndAlso : Expression.OrElse;

            Expression bind(Expression l, Expression r) =>
                l == null ? r : binder(l, r);

            foreach (var rule in rules)
            {
                if (rule.Children().Any(c => c.Path == nameof(condition)))
                {
                    var right = ParseTree<T>(rule, parameterExpression);
                    left = bind(left, right);
                    continue;
                }

                string @operator = rule[nameof(@operator)].ToString();
                string type = rule[nameof(type)].ToString();
                string field = rule[nameof(field)].ToString();

                JToken value = rule[nameof(value)];


                if (@operator == In)
                {
                    var contains = MethodContains.MakeGenericMethod(typeof(string));
                    object val = value.Select(e => e.ToString())
                        .ToList();
                    var property = field.Split('.').Aggregate((Expression)parameterExpression, Expression.Property);
                    var right = Expression.Call(
                        contains,
                        Expression.Constant(val),
                        property);
                    left = bind(left, right);
                }
                else
                {
                    object val = value.ToString();
                    var right = ExpressionUtils.BuildPredicateExpression(field, @operator, val, parameterExpression);
                    left = bind(left, right);
                }
            }

            return left;
        }

        public Expression<Func<T, bool>> ParseExpressionOf<T>(JToken doc)
        {
            var itemExpression = Expression.Parameter(typeof(T));
            var conditions = ParseTree<T>(doc, itemExpression);
            if (conditions.CanReduce)
            {
                conditions = conditions.ReduceAndCheck();
            }

            Console.WriteLine(conditions.ToString());

            var query = Expression.Lambda<Func<T, bool>>(conditions, itemExpression);
            return query;
        }

    }

}
