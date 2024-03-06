using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace CarShareAd.Utilities
{
    public class GeneralUtility
    {
        public async Task<List<T>> OrderListAsync<T>(ListResultDto<T> items, string sorting)
        {
            var parts = sorting.Split(' ');
            string propertyName = parts[0];
            propertyName = char.ToUpper(propertyName[0]) + propertyName[1..];
            bool isDescending = parts.Length > 1 && parts[1].ToLower() == "desc";
            PropertyInfo propertyInfo = typeof(T).GetProperty(propertyName) 
                ?? throw new ArgumentException($"Property {propertyName} not found in type {typeof(T).Name}");
            if (isDescending)
            {
                return await Task.FromResult(items.Items.OrderByDescending(t => propertyInfo.GetValue(t, null)).ToList());
            }
            else
            {
                return await Task.FromResult(items.Items.OrderBy(t => propertyInfo.GetValue(t, null)).ToList());
            }
        }

        public bool IsValidUrl(string url)
        {
            var canCreate = Uri.TryCreate(url, UriKind.Absolute, out var uriResult);
            if (canCreate) 
            {
                var isHttps = uriResult.Scheme == Uri.UriSchemeHttps;
                return canCreate && isHttps;
            }

            return false;
        }
    }
}
