namespace UTMO.Common.EnumDecorators
{
    using System;

    public static class EnumHelpers
    {
        public static string GetName<T>(this Enum value)
            where T : Attribute, IEnumDisplayName
        {
            var type = value.GetType();
            var fi = type.GetField(value.ToString());
            if (!(fi.GetCustomAttributes(typeof(T), false) is T[] attrs) ||
                attrs?.Length <= 0)
            {
                return value.ToString();
            }

            return attrs[0].Name ?? value.ToString();
        }
        
        public static string UseName(this Enum value)
        {
            return value.GetName<EnumDisplayNameAttribute>();
        }
    }
}