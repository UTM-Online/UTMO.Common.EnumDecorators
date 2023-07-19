namespace UTMO.Common.EnumDecorators
{
    using System;

    public class IgnoreEnumAttribute : EnumDisplayNameAttribute
    {
        public IgnoreEnumAttribute() : base(string.Empty)
        {
        }
    }
}