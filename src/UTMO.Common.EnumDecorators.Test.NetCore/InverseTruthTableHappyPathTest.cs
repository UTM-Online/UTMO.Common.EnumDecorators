// // ***********************************************************************
// // Assembly         : UTMO.Common.EnumDecorators.Test.NetCore
// // Author           : Josh Irwin (joirwi)
// // Created          : 07/21/2023
// //
// // Last Modified By : Josh Irwin (joirwi)
// // Last Modified On : 07/21/2023 1:28 PM
// // ***********************************************************************
// // <copyright file="InverseTruthTableHappyPathTest.cs" company="Microsoft Corp">
// //     Copyright (c) Microsoft Corporation. All rights reserved.
// // </copyright>
// // <summary></summary>
// // ***********************************************************************

namespace UTMO.Common.EnumDecorators.Test.NetCore
{
    using Tests.Common;

    public class InverseTruthTableHappyPathTest
    {
        [Fact]
        public void FirstValueTest()
        {
            Assert.Equal(TestEnum.First, TestTruthTable.InverseTestEnumTruthTable[TestEnum.First.UseName()]);
        }
        
        [Fact]
        public void SecondValueTest()
        {
            Assert.Equal(TestEnum.Second, TestTruthTable.InverseTestEnumTruthTable[TestEnum.Second.UseName()]);
        }
        
        [Fact]
        public void ThirdValueTest()
        {
            Assert.Equal(TestEnum.Third, TestTruthTable.InverseTestEnumTruthTable[TestEnum.Third.UseName()]);
        }
        
        [Fact]
        public void FourthValueTest()
        {
            Assert.Equal(TestEnum.Fourth, TestTruthTable.InverseTestEnumTruthTable[TestEnum.Fourth.UseName()]);
        }
    }
}