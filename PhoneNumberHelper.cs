using System;

//把電話處理邏輯抽出來並測試：將格式化、檢查電話號碼的程式移到獨立類別，練習單元測試，
//例如測試空字串、位數錯誤、不是 09 開頭等情況。
namespace MyWinFormsDemo
{
    internal static class PhoneNumberHelper
    {
        public static bool IsValid(string digits) =>
            digits.Length == 10 &&
            digits.StartsWith("09", StringComparison.Ordinal) &&
            digits.All(char.IsDigit);

        public static string Format(string digits)
        {
            if (digits.Length <= 4)
                return digits;

            if (digits.Length <= 7)
                return $"{digits[..4]}-{digits[4..]}";

            return $"{digits[..4]}-{digits[4..7]}-{digits[7..]}";
        }
    }
}