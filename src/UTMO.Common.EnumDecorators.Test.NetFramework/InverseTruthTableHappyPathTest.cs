// // ***********************************************************************
// // Assembly         : UTMO.Common.EnumDecorators.Test.NetFramework
// // Author           : Josh Irwin (joirwi)
// // Created          : 07/21/2023
// //
// // Last Modified By : Josh Irwin (joirwi)
// // Last Modified On : 07/21/2023 1:33 PM
// // ***********************************************************************
// // <copyright file="InverseTruthTableHappyPathTest.cs" company="Microsoft Corp">
// //     Copyright (c) Microsoft Corporation. All rights reserved.
// // </copyright>
// // <summary></summary>
// // ***********************************************************************

namespace UTMO.Common.EnumDecorators.Test.NetFramework
{
    using Tests.Common;
    using Xunit;

    public class InverseTruthTableHappyPathTest
    {
        [Fact]
        public void FirstValueTest()
        {
            Assert.Equal(TestEnum.First, TestTruthTable.TestEnumTruthTable[TestEnum.First].GetEnumFromDisplayName<TestEnum>());
        }
        
        [Fact]
        public void SecondValueTest()
        {
            Assert.Equal(TestEnum.Second, TestTruthTable.TestEnumTruthTable[TestEnum.Second].GetEnumFromDisplayName<TestEnum>());
        }
        
        [Fact]
        public void ThirdValueTest()
        {
            Assert.Equal(TestEnum.Third, TestTruthTable.TestEnumTruthTable[TestEnum.Third].GetEnumFromDisplayName<TestEnum>());
        }
        
        [Fact]
        public void FourthValueTest()
        {
            Assert.Equal(TestEnum.Fourth, TestTruthTable.TestEnumTruthTable[TestEnum.Fourth].GetEnumFromDisplayName<TestEnum>());
        }
    }
}