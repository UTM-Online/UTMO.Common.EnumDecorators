namespace UTMO.Common.EnumDecorators
{
    using System;

    public sealed class EnumDisplayNameAttribute : Attribute, IEnumDisplayName
    {
        public EnumDisplayNameAttribute(string displayName)
        {
            this.Name = displayName;
        }

        public string Name { get; }
    }
}