namespace UTMO.Common.EnumDecorators.Tests.Common
{
    public enum TestEnum
    {
        [EnumDisplayName("Alpha")]
        First,
        
        [EnumDisplayName("Beta")]
        Second,
        
        [EnumDisplayName("Gamma")]
        Third,
        
        [EnumDisplayName("Delta")]
        Fourth,
    }
}