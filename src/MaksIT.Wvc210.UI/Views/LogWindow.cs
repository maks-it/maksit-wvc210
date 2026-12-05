using Avalonia.Controls;
using MaksIT.Core.UI.Logs;
using MaksIT.Wvc210.Shared;
using CoreLog = MaksIT.Core.UI.Logs.LogWindow;


namespace MaksIT.Wvc210.UI.Views;

public static class LogWindow {
  public static Task ShowAsync(Window owner) =>
    CoreLog.ShowAsync(owner, new DesktopLogOptions {
      Directory = ErrorReport.LogsDirectory
    });
}
