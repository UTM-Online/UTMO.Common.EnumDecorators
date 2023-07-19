namespace UTMO.Common.EnumDecorators
{
    // ReSharper disable once ClassNeverInstantiated.Global
    public class IgnoreEnumAttribute : EnumDisplayNameAttribute
    {
        public IgnoreEnumAttribute() : base(string.Empty)
        {
        }
    }
}