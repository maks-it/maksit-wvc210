using Avalonia.Controls;
using MaksIT.Wvc210.Shared;
using CoreAbout = MaksIT.Core.UI.About.AboutWindow;
using CoreContact = MaksIT.Core.UI.About.AppContact;
using CoreInfo = MaksIT.Core.UI.About.DesktopAppInfo;


namespace MaksIT.Wvc210.UI.Views;

public static class AboutWindow {
  public static Task ShowAsync(Window owner) =>
    CoreAbout.ShowAsync(owner, new CoreInfo {
      Brand = AppInfo.Brand,
      ProductName = AppInfo.ProductName,
      Summary = AppInfo.Summary,
      Version = AppInfo.ReadVersion(),
      Credits = AppInfo.Credits,
      License = AppInfo.License,
      Copyright = AppInfo.Copyright,
      Site = "maks-it.com",
      SiteUri = AppInfo.SiteUri,
      Contacts = [
        new CoreContact(AppInfo.Info.Role, AppInfo.Info.Address),
        new CoreContact(AppInfo.Privacy.Role, AppInfo.Privacy.Address),
        new CoreContact(AppInfo.Security.Role, AppInfo.Security.Address),
        new CoreContact(AppInfo.Support.Role, AppInfo.Support.Address)
      ]
    });
}
