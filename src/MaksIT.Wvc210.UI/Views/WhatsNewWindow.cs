using Avalonia.Controls;
using MaksIT.Wvc210.Shared;
using MaksIT.Wvc210.UI.ViewModels;
using CoreWhatsNew = MaksIT.Core.UI.WhatsNew.WhatsNewWindow;


namespace MaksIT.Wvc210.UI.Views;

public static class WhatsNewWindow {
  public static Task ShowIfNeededAsync(Window owner, MainViewModel model) =>
    CoreWhatsNew.ShowIfNeededAsync(
      owner,
      ReleaseNotes.Text(),
      AppInfo.ReadVersion(),
      model.WhatsNewSeenVersion,
      model.SettingsExisted,
      model.RememberWhatsNew);
}
