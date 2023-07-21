// // ***********************************************************************
// // Assembly         : UTMO.Common.EnumDecorators.EFCore.ValueConverters
// // Author           : Josh Irwin (joirwi)
// // Created          : 07/21/2023
// //
// // Last Modified By : Josh Irwin (joirwi)
// // Last Modified On : 07/21/2023 3:20 PM
// // ***********************************************************************
// // <copyright file="ConverterExtensions.cs" company="Microsoft Corp">
// //     Copyright (c) Microsoft Corporation. All rights reserved.
// // </copyright>
// // <summary></summary>
// // ***********************************************************************

namespace UTMO.Common.EnumDecorators.EFCore.ValueConverters
{
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public static class ConverterExtensions
    {
        public static PropertyBuilder<T> HasEnumDisplayNameConverter<T>(this PropertyBuilder<T> propertyBuilder) where T : struct, Enum
        {
            return propertyBuilder.HasConversion(new EnumDisplayNameConverter<T>());
        }
    }
}