#:property TargetFramework=net10.0-windows
#:property PublishAot=false
#:package FlaUI.UIA3@5.0.0

using System.Diagnostics;

Trace.Listeners.Add(new TextWriterTraceListener(Console.Error));
Trace.AutoFlush = true;

try
{
    // ここに次のステップから RPA 操作を追加する。
    Console.WriteLine("Template is ready.");
}
catch (Exception ex)
{
    Trace.TraceError(ex.ToString());
    throw;
}
