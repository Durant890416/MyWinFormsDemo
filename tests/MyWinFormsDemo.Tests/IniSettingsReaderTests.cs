namespace MyWinFormsDemo.Tests;

public class IniSettingsReaderTests
{
    [Fact]
    public void ReadValue_ReturnsValueFromMatchingSection()
    {
        string filePath = Path.Combine(
            Path.GetTempPath(),
            $"{Guid.NewGuid():N}.ini");

        try
        {
            File.WriteAllText(filePath,
                """
                # 設定檔
                [Storage]
                Directory=C:\Data\Contacts
                """);

            string value = IniSettingsReader.ReadValue(
                filePath,
                "Storage",
                "Directory");

            Assert.Equal(@"C:\Data\Contacts", value);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void ReadValue_ThrowsWhenKeyIsMissing()
    {
        string filePath = Path.Combine(
            Path.GetTempPath(),
            $"{Guid.NewGuid():N}.ini");

        try
        {
            File.WriteAllText(filePath, "[Storage]\nOther=value");

            Assert.Throws<InvalidDataException>(() =>
                IniSettingsReader.ReadValue(filePath, "Storage", "Directory"));
        }
        finally
        {
            File.Delete(filePath);
        }
    }
}
