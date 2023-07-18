using System;
using Xunit;

namespace UTMO.Common.EnumDecorators.Test.NetFramework.Common
{
    using EnumDecorators.Tests.Common;

    public class TruthTableHappyPathTests
    {
        [Fact]
        public void FirstValueTest()
        {
            Assert.True(string.Equals(TestTruthTable.TestEnumTruthTable[TestEnum.First], TestEnum.First.UseName()));
        }
        
        [Fact]
        public void SecondValueTest()
        {
            Assert.True(string.Equals(TestTruthTable.TestEnumTruthTable[TestEnum.Second], TestEnum.Second.UseName()));
        }
        
        [Fact]
        public void ThirdValueTest()
        {
            Assert.True(string.Equals(TestTruthTable.TestEnumTruthTable[TestEnum.Third], TestEnum.Third.UseName()));
        }
        
        [Fact]
        public void FourthValueTest()
        {
            Assert.True(string.Equals(TestTruthTable.TestEnumTruthTable[TestEnum.Fourth], TestEnum.Fourth.UseName()));
        }
    }
}