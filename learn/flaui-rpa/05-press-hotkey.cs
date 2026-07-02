#:property TargetFramework=net10.0-windows
#:property PublishAot=false
#:package FlaUI.UIA3@5.0.0

using System.Diagnostics;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.Core.Input;
using FlaUI.Core.WindowsAPI;
using FlaUI.UIA3;

Trace.Listeners.Add(new TextWriterTraceListener(Console.Error));
Trace.AutoFlush = true;

try
{
    // 操作対象のアプリケーションプロセスを 1 つに決める。
    Process notepadProcess = GetSingleProcessWithMainWindow("notepad");
    int processId = notepadProcess.Id;

    using Application application = Application.Attach(notepadProcess);
    using UIA3Automation automation = new();

    // プロセスからメインウィンドウを取得し、以降の操作対象にする。
    var mainWindow = application.GetMainWindow(automation);
    if (mainWindow is null)
    {
        throw new InvalidOperationException("Notepad main window was not found.");
    }

    // このステップでは、アプリ全体を操作対象にできたことを確認する。
    mainWindow.Focus();

    // メインウィンドウの中から、実際にキー入力したい本文領域を探す。
    var textArea = FindTextArea(mainWindow);
    textArea.Focus();

    // フォーカス済みの本文領域へ文字を入力する。
    Keyboard.Type("Hello from FlaUI file-based app.");

    // Ctrl キーを押している間に S キーを入力し、保存ホットキーを送信する。
    using (Keyboard.Pressing(VirtualKeyShort.CONTROL))
    {
        Keyboard.Type(VirtualKeyShort.KEY_S);
    }

    Console.WriteLine($"Sent Ctrl+S to Notepad. ProcessId={processId}");
}
catch (Exception ex)
{
    Trace.TraceError(ex.ToString());
    throw;
}

static Process GetSingleProcessWithMainWindow(string processName)
{
    Process[] processes = Process.GetProcessesByName(processName)
        .Where(process => process.MainWindowHandle != IntPtr.Zero)
        .ToArray();

    if (processes.Length == 0)
    {
        throw new InvalidOperationException($"Process with a main window was not found. ProcessName={processName}");
    }

    if (processes.Length > 1)
    {
        throw new InvalidOperationException($"Multiple processes with main windows were found. ProcessName={processName}, Count={processes.Length}");
    }

    return processes[0];
}

static AutomationElement FindTextArea(AutomationElement mainWindow)
{
    var textArea = mainWindow.FindFirstDescendant(cf => cf.ByControlType(ControlType.Document))
        ?? mainWindow.FindFirstDescendant(cf => cf.ByControlType(ControlType.Edit));

    if (textArea is null)
    {
        throw new InvalidOperationException("Notepad text area was not found.");
    }

    return textArea;
}
