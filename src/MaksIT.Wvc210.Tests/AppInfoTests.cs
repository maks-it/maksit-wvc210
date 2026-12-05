using System.Reflection;
using MaksIT.Wvc210.Shared;


namespace MaksIT.Wvc210.Tests;

public class AppInfoTests {
  [Fact]
  public void Credits_and_email_are_maksit() {
    Assert.Equal("MaksIT", AppInfo.Brand);
    Assert.Equal("Maksym Sadovnychyy", AppInfo.Credits);
    Assert.Equal("info@maks-it.com", AppInfo.Info.Address);
    Assert.Equal("privacy@maks-it.com", AppInfo.Privacy.Address);
    Assert.Equal("security@maks-it.com", AppInfo.Security.Address);
    Assert.Equal("support@maks-it.com", AppInfo.Support.Address);
    Assert.Equal("mailto:info@maks-it.com", AppInfo.Info.Uri);
  }

  [Fact]
  public void Copyright_is_current_year_without_a_range() {
    var year = DateTime.UtcNow.Year.ToString();
    Assert.Contains(year, AppInfo.Copyright);
    Assert.DoesNotContain("–", AppInfo.Copyright);
  }

  [Fact]
  public void ReadVersion_uses_assembly_informational_version() {
    var assembly = typeof(AppInfo).Assembly;
    var informational = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
      ?? throw new InvalidOperationException("AssemblyInformationalVersionAttribute missing.");
    var expected = informational.Split('+', 2)[0];
    var version = AppInfo.ReadVersion(assembly);
    Assert.Equal(expected, version.Split('+', 2)[0]);
  }
}
