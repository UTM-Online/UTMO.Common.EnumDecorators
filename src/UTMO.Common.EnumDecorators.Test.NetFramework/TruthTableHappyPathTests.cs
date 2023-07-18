using System;
using Xunit;

namespace UTMO.Common.EnumDecorators.Test.NetFramework
{
    using EnumDecorators.Tests.Common;

    public class TruthTableHappyPathTests
    {
        [Fact]
        public void FirstValueTest()
        {
            Assert.Equal(TestTruthTable.TestEnumTruthTable[TestEnum.First], TestEnum.First.UseName());
        }
        
        [Fact]
        public void SecondValueTest()
        {
            Assert.Equal(TestTruthTable.TestEnumTruthTable[TestEnum.Second], TestEnum.Second.UseName());
        }
        
        [Fact]
        public void ThirdValueTest()
        {
            Assert.Equal(TestTruthTable.TestEnumTruthTable[TestEnum.Third], TestEnum.Third.UseName());
        }
        
        [Fact]
        public void FourthValueTest()
        {
            Assert.Equal(TestTruthTable.TestEnumTruthTable[TestEnum.Fourth], TestEnum.Fourth.UseName());
        }
    }
}