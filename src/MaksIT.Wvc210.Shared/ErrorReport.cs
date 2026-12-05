using System.Reflection;
using MaksIT.Core.Desktop;


namespace MaksIT.Wvc210.Shared;

/// <summary>Formats unhandled exceptions for a copyable dialog and a crash log file.</summary>
public static class ErrorReport {
  public static string Capture(Exception exception) =>
    CrashReport.Capture(exception, "WVC210 " + Version(), "MaksIT", LogsDirectory);

  public static string Format(Exception exception) =>
    CrashReport.Format(exception, "WVC210 " + Version(), "MaksIT");

  public static string LogsDirectory() =>
    Path.Combine(
      Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
      "MaksIT",
      "WVC210",
      "logs");

  private static string Version() {
    var version = Assembly.GetEntryAssembly()?.GetName().Version;

    return version is null ? "" : version.ToString();
  }
}
