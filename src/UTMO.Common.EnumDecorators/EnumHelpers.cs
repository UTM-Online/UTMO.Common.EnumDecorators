namespace UTMO.Common.EnumDecorators
{
    using System;

    public static class EnumHelpers
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public static string GetName<T>(this Enum value)
            where T : Attribute, IEnumDisplayName
        {
            var type = value.GetType();
            var fi = type.GetField(value.ToString());
            if (!(fi.GetCustomAttributes(typeof(T), false) is T[] attrs) ||
                attrs.Length <= 0)
            {
                return value.ToString();
            }
            
            // check if the enum has the IgnoreEnumAttribute applied and return empty string if it does
            if (attrs[0] is IgnoreEnumAttribute)
            {
                return string.Empty;
            }
            
            return attrs[0].Name ?? value.ToString();
        }
        
        public static string UseName(this Enum value)
        {
            return value.GetName<EnumDisplayNameAttribute>();
        }
        
        // create a method that takes a string and finds the enum that has the EnumDisplayNameAttribute with the same value
        public static T GetEnumFromDisplayName<T>(this string displayName)
            where T : Enum
        {
            var type = typeof(T);
            var fields = type.GetFields();
            foreach (var field in fields)
            {
                if (!(field.GetCustomAttributes(typeof(EnumDisplayNameAttribute), false) is EnumDisplayNameAttribute[] attrs) ||
                    attrs.Length <= 0)
                {
                    continue;
                }
                
                // check if the enum has the IgnoreEnumAttribute applied and return empty string if it does
                if (attrs[0] is IgnoreEnumAttribute)
                {
                    continue;
                }
                
                if (attrs[0].Name == displayName)
                {
                    return (T)field.GetValue(null);
                }
            }
            
            return default;
        }
    }
}