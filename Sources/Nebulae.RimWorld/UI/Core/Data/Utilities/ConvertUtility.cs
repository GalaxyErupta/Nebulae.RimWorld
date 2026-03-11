using System;

namespace Nebulae.RimWorld.UI.Core.Data.Utilities
{
    internal static class ConvertUtility
    {
        public static bool IsConvertible(Type sourceType, Type targetType)
        {
            const int ConvertibleTypeCodeMask =
                (1 << (int)TypeCode.String) |
                (1 << (int)TypeCode.Int32) | (1 << (int)TypeCode.Int64) |
                (1 << (int)TypeCode.Single) | (1 << (int)TypeCode.Double) |
                (1 << (int)TypeCode.Decimal) | (1 << (int)TypeCode.Boolean) |
                (1 << (int)TypeCode.Byte) | (1 << (int)TypeCode.Int16) |
                (1 << (int)TypeCode.UInt32) | (1 << (int)TypeCode.UInt64) |
                (1 << (int)TypeCode.UInt16) | (1 << (int)TypeCode.SByte);

            const int CharConvertibleTypeCodeMask =
                (1 << (int)TypeCode.String) |
                (1 << (int)TypeCode.Int32) | (1 << (int)TypeCode.Int64) |
                (1 << (int)TypeCode.Byte) | (1 << (int)TypeCode.Int16) |
                (1 << (int)TypeCode.UInt32) | (1 << (int)TypeCode.UInt64) |
                (1 << (int)TypeCode.UInt16) | (1 << (int)TypeCode.SByte);

            TypeCode sourceTypeCode = Type.GetTypeCode(sourceType);
            TypeCode targetTypeCode = Type.GetTypeCode(targetType);

            if (sourceTypeCode is TypeCode.DateTime)
            {
                return targetTypeCode is TypeCode.String;
            }

            if (targetTypeCode is TypeCode.DateTime)
            {
                return sourceTypeCode is TypeCode.String;
            }

            if (sourceTypeCode is TypeCode.Char)
            {
                return (CharConvertibleTypeCodeMask & (1 << (int)targetTypeCode)) != 0;
            }

            if (targetTypeCode is TypeCode.Char)
            {
                return (CharConvertibleTypeCodeMask & (1 << (int)sourceTypeCode)) != 0;
            }

            return (ConvertibleTypeCodeMask & (1 << (int)sourceTypeCode)) != 0
                && (ConvertibleTypeCodeMask & (1 << (int)targetTypeCode)) != 0;
        }
    }
}
