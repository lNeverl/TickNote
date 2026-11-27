using Microsoft.Data.Sqlite;

namespace SedentaryReminder;

internal static class DiagnosticLog
{
    private const long MaxFileSize = 1024 * 1024;
    private static readonly object Sync = new();
    private static string? _path;

    internal static void Start()
    {
        var localData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if (localData.Length == 0) return;
        _path = Path.Combine(localData, "TickNote", "diagnostics", "ticknote.log");
        Write($"app.start version={AppInfo.Version}");
    }

    internal static void Write(string message, Exception? error = null)
    {
        if (_path is not string path) return;
        lock (Sync)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                var file = new FileInfo(path);
                if (file.Exists && file.Length >= MaxFileSize)
                    File.Move(path, path + ".1", overwrite: true);

                // 异常消息可能包含数据路径或文字。类型、错误码和调用栈足以定位代码路径。
                var details = error == null ? "" : $" exception={error.GetType().FullName} hresult=0x{error.HResult:X8}";
                if (error is SqliteException sqlite)
                    details += $" sqlite={sqlite.SqliteErrorCode}/{sqlite.SqliteExtendedErrorCode}";
                if (error?.StackTrace is string stack) details += Environment.NewLine + stack;
                File.AppendAllText(path, $"{DateTimeOffset.Now:O} pid={Environment.ProcessId} {message}{details}{Environment.NewLine}");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // 诊断日志不可写时，提醒和草稿仍按正常流程处理。
            }
        }
    }
}
