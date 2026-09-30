using CommunityToolkit.Mvvm.Input;
using MaksIT.Wvc210.Client;
using MaksIT.Wvc210.Shared;


namespace MaksIT.Wvc210.UI.ViewModels;

public partial class AboutViewModel : ViewModelBase {
  public string ProductName => AppInfo.ProductName;
  public string Brand => AppInfo.Brand;
  public string Version { get; } = AppInfo.ReadVersion();
  public string Credits => AppInfo.Credits;
  public AppContact InfoContact => AppInfo.Info;
  public AppContact PrivacyContact => AppInfo.Privacy;
  public AppContact SecurityContact => AppInfo.Security;
  public AppContact SupportContact => AppInfo.Support;
  public string Copyright => AppInfo.Copyright;
  public string License => AppInfo.License;
  public string Summary => AppInfo.Summary;

  [RelayCommand]
  private void OpenContact(string? uri) {
    if (string.IsNullOrWhiteSpace(uri))
      return;
    ExternalApps.OpenUrl(uri);
  }

  [RelayCommand]
  private void OpenSite() =>
    ExternalApps.OpenUrl(AppInfo.SiteUri);
}
