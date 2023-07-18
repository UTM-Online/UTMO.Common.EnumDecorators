namespace UTMO.Common.EnumDecorators.Tests.Common
{
    using System.Collections.Generic;

    public struct TestTruthTable
    {
        public static Dictionary<TestEnum, string> TestEnumTruthTable { get; } = new Dictionary<TestEnum, string>()
        {
            { TestEnum.First, "Alpha" },
            { TestEnum.Second, "Beta" },
            { TestEnum.Third, "Gamma" },
            { TestEnum.Fourth, "Delta" },
        };
    }
}