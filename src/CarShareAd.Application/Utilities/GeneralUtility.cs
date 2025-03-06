using CarShareAd.Advertisements;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using Volo.Abp.Application.Dtos;

namespace CarShareAd.Utilities
{
    public static class GeneralUtility
    {
        public static List<T> OrderList<T>(ListResultDto<T> items, string sorting)
        {
            var parts = sorting.Split(' ');
            string propertyName = parts[0];
            propertyName = char.ToUpper(propertyName[0]) + propertyName[1..];
            bool isDescending = parts.Length > 1 && parts[1].ToLower() == "desc";
            PropertyInfo propertyInfo = typeof(T).GetProperty(propertyName) 
                ?? throw new ArgumentException($"Property {propertyName} not found in type {typeof(T).Name}");
            if (isDescending)
            {
                return items.Items.OrderByDescending(t => propertyInfo.GetValue(t, null)).ToList();
            }
            else
            {
                return items.Items.OrderBy(t => propertyInfo.GetValue(t, null)).ToList();
            }
        }

        public static IQueryable<T> OrderBy<T>(this IQueryable<T> source, string sorting)
        {
            string sortProperty = sorting?.Split(' ')[0] ?? "CreationTime desc";
            bool isDescending = sorting?.EndsWith(" desc") ?? false;
            var entityType = typeof(T);
            var property = entityType.GetProperty(CapitalizeFirstLetter(sortProperty));

            if (property == null)
            {
                return source.OrderBy(e => sorting ?? nameof(Advertisement.CreationTime).ToLower());
            }

            var parameter = Expression.Parameter(entityType, "p");
            var propertyAccess = Expression.MakeMemberAccess(parameter, property);
            var orderByExpression = Expression.Lambda(propertyAccess, parameter);
            var methodName = isDescending ? "OrderByDescending" : "OrderBy";
            var resultExpression = Expression.Call(typeof(Queryable), methodName,
                new Type[] { entityType, property.PropertyType }, source.Expression,
                Expression.Quote(orderByExpression));
            return source.Provider.CreateQuery<T>(resultExpression);
        }

        private static string CapitalizeFirstLetter(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                throw new ArgumentException("Input cannot be null or empty.", nameof(input));
            }

            return char.ToUpper(input[0]) + input.Substring(1);
        }
    }
}
