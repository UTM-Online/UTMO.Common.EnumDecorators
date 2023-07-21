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

        public static Dictionary<string, TestEnum> InverseTestEnumTruthTable { get; } = new Dictionary<string, TestEnum>()
        {
            { "Alpha", TestEnum.First },
            { "Beta", TestEnum.Second },
            { "Gamma", TestEnum.Third },
            { "Delta", TestEnum.Fourth },
        };
    }
}