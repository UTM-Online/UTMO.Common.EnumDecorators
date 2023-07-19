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
    }
}