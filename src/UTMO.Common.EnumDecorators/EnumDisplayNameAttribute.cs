namespace UTMO.Common.EnumDecorators
{
    using System;

    public class EnumDisplayNameAttribute : Attribute, IEnumDisplayName
    {
        public EnumDisplayNameAttribute(string displayName)
        {
            this.Name = displayName;
        }

        public string Name { get; }
    }
}