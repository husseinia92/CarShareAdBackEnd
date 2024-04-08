using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarShareAd.Firebase.FlatDictionary
{
    internal static class Extensions
    {
        internal static bool IsValueTypeOrString(this Type type)
        {
            return type.IsValueType || type == typeof(string);
        }

        internal static string ToStringValueType(this object value)
        {
            if (value is DateTime)
            {
                DateTime dt;
                DateTime.TryParse(value.ToString(), out dt);
                return dt.ToString("o");
            }
            if (value is bool)
            {
                return ((bool)value).ToStringLowerCase();
            }
            return value.ToString();

        }

        internal static bool IsIEnumerable(this Type type)
        {
            return typeof(IEnumerable).IsAssignableFrom(type);
        }

        internal static string ToStringLowerCase(this bool boolean)
        {
            return boolean ? "true" : "false";
        }
    }
}
