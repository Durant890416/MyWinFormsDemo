namespace MyWinFormsDemo.Tests;

public class PhoneNumberHelperTests
{
    [Theory]
    [InlineData("0912345678", true)]
    [InlineData("", false)]
    [InlineData("091234567", false)]
    [InlineData("09123456789", false)]
    [InlineData("0812345678", false)]
    [InlineData("09abcdefgh", false)]
    public void IsValid_ReturnsExpectedResult(string digits, bool expected)
    {
        Assert.Equal(expected, PhoneNumberHelper.IsValid(digits));
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("0912", "0912")]
    [InlineData("09123", "0912-3")]
    [InlineData("0912345", "0912-345")]
    [InlineData("09123456", "0912-345-6")]
    [InlineData("0912345678", "0912-345-678")]
    public void Format_GroupsDigitsAtExpectedBoundaries(string digits, string expected)
    {
        Assert.Equal(expected, PhoneNumberHelper.Format(digits));
    }
}
