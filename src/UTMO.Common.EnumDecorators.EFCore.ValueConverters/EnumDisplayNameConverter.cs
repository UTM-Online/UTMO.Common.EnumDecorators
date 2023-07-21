// // ***********************************************************************
// // Assembly         : UTMO.Common.EnumDecorators.EFCore.ValueConverters
// // Author           : Josh Irwin (joirwi)
// // Created          : 07/21/2023
// //
// // Last Modified By : Josh Irwin (joirwi)
// // Last Modified On : 07/21/2023 3:07 PM
// // ***********************************************************************
// // <copyright file="EnumDisplayNameConverter.cs" company="Microsoft Corp">
// //     Copyright (c) Microsoft Corporation. All rights reserved.
// // </copyright>
// // <summary></summary>
// // ***********************************************************************

namespace UTMO.Common.EnumDecorators.EFCore.ValueConverters
{
    using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

    public class EnumDisplayNameConverter<T> : ValueConverter<T,string> where T : struct, Enum
    {
        public EnumDisplayNameConverter() : base(
            x => GetDisplayNameString(x), 
            x => GetEnumValue(x))
        {
        }
        
        private static string GetDisplayNameString(T value) => value.UseName();

        private static T GetEnumValue(string value) => value.GetEnumFromDisplayName<T>();
    }
}