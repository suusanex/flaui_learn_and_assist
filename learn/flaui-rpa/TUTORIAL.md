# C# と FlaUI で Notepad を操作する最小チュートリアル

このチュートリアルでは、.NET の File-based Apps 形式で作成した C# スクリプトを 1 つずつ実行しながら、FlaUI による RPA の最小構成を確認します。

各スクリプトは、前のステップの内容を残したまま処理を追加しています。順番に読むことで、RPA スクリプトが「アプリを見つける」「ウィンドウを操作対象にする」「入力欄を見つける」「キー入力する」「ホットキーを送る」という流れで組み立てられることを確認できます。

## 事前準備

### 必要な環境

- Windows
- .NET 10 SDK 以降
- Notepad

このチュートリアルでは `.csproj` を作成しません。各 `.cs` ファイルの先頭にある `#:property` と `#:package` により、File-based Apps として実行します。

### 実行する場所

リポジトリのルートディレクトリで実行します。

```powershell
cd D:\Data\git\flaui_learn_and_assist
```

### Notepad を起動する

`02` 以降は、操作対象として Notepad のウィンドウが 1 つ必要です。次のどちらかの方法で Notepad を起動します。

```powershell
notepad
```

または、Windows のスタートメニューから Notepad を起動します。

人手での作業が必要: Notepad のウィンドウは 1 つだけ開いた状態にしてください。複数の Notepad ウィンドウがある場合、スクリプトは操作対象を決められないため失敗します。

## 01. 何もしないテンプレートを実行する

最初に、RPA 操作をまだ行わないテンプレートを実行します。

```powershell
dotnet run --file learn/flaui-rpa/01-empty-template.cs
```

成功すると、次のような出力になります。

```text
Template is ready.
```

### この手順で理解すること

`01-empty-template.cs` は、以降のスクリプトで共通して使う最小の型を示します。

```csharp
#:property TargetFramework=net10.0-windows
#:property PublishAot=false
#:package FlaUI.UIA3@5.0.0
```

- `TargetFramework=net10.0-windows` は、Windows UI を操作するために Windows 向けのターゲットフレームワークを指定しています。
- `PublishAot=false` は、File-based Apps の publish 時に AOT 前提の制約へ寄せないための指定です。
- `#:package FlaUI.UIA3@5.0.0` は、NuGet から FlaUI の UIA3 実装を参照します。

また、次の `try` / `catch` は、失敗時に例外内容をトレースログへ出力するための基本形です。

```csharp
try
{
    Console.WriteLine("Template is ready.");
}
catch (Exception ex)
{
    Trace.TraceError(ex.ToString());
    throw;
}
```

ここではまだ Notepad を探さず、FlaUI による UI 操作も行いません。

## 02. Notepad のメインウィンドウをアクティブ化する

次に、起動済みの Notepad を見つけて、メインウィンドウをアクティブ化します。

```powershell
dotnet run --file learn/flaui-rpa/02-activate-notepad-window.cs
```

成功すると、次のような出力になります。

```text
Activated Notepad window. ProcessId=12345
```

### 01 から増えたこと

`02` では、FlaUI を使うための `using` が追加されています。

```csharp
using FlaUI.Core;
using FlaUI.UIA3;
```

次に、操作対象の Notepad プロセスを取得します。

```csharp
Process notepadProcess = GetSingleProcessWithMainWindow("notepad");
int processId = notepadProcess.Id;
```

`GetSingleProcessWithMainWindow` は、`Process.GetProcessesByName("notepad")` で Notepad プロセスを列挙し、その中から `MainWindowHandle` を持つものだけを残します。

```csharp
Process[] processes = Process.GetProcessesByName(processName)
    .Where(process => process.MainWindowHandle != IntPtr.Zero)
    .ToArray();
```

現代の Notepad は、ウィンドウが 1 つでも `notepad` プロセスが複数見える場合があります。そのため、「Notepad プロセスが 1 つ」ではなく、「メインウィンドウを持つ Notepad プロセスが 1 つ」という条件で対象を選びます。

対象プロセスを決めた後、FlaUI の `Application.Attach` で既存プロセスへ接続します。

```csharp
using Application application = Application.Attach(notepadProcess);
using UIA3Automation automation = new();
```

`UIA3Automation` は、Windows の UI Automation API を FlaUI から利用するための入り口です。

その後、プロセスのメインウィンドウを取得します。

```csharp
var mainWindow = application.GetMainWindow(automation);
```

最後に、取得したメインウィンドウへフォーカスを移します。

```csharp
mainWindow.Focus();
```

この時点で理解するべきことは、RPA の最初の操作対象は画面上の座標ではなく、起動中のアプリケーションプロセスと、そのメインウィンドウであるという点です。

## 03. メインウィンドウ内の本文領域へフォーカスする

次に、メインウィンドウの中から Notepad の本文入力領域を探してフォーカスします。

```powershell
dotnet run --file learn/flaui-rpa/03-focus-text-area.cs
```

成功すると、次のような出力になります。

```text
Focused Notepad text area. ProcessId=12345
```

### 02 から増えたこと

`03` では、UI 要素とコントロール種別を扱うための `using` が追加されています。

```csharp
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
```

`02` で取得した `mainWindow` から、本文入力領域を探す処理が追加されています。

```csharp
var textArea = FindTextArea(mainWindow);
textArea.Focus();
```

`FindTextArea` は、メインウィンドウ配下の UI Automation ツリーを検索し、本文領域らしい要素を取得します。

```csharp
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
```

ここでは、最初に `ControlType.Document` を探し、見つからなければ `ControlType.Edit` を探します。Notepad の本文領域は Windows の版によって UI Automation 上の見え方が変わる可能性があるためです。

### ControlType をどう調べるか

実際のアプリで `ControlType.Document` や `ControlType.Edit` を推測だけで決めるのは危険です。候補を調べる方法は主に 2 つあります。

1 つ目は、FlaUInspect などの UI Automation inspection tool を使う方法です。対象アプリを開き、入力欄やボタンを選択して、`ControlType`、`AutomationId`、`Name`、親子関係を確認します。実務ではこの方法が最も分かりやすく、セレクターを決める根拠を残しやすくなります。

2 つ目は、FlaUI スクリプトで UIA ツリーを出力する方法です。メインウィンドウ配下の要素を列挙して、`ControlType`、`AutomationId`、`Name` を標準出力へ出す調査用スクリプトを作ると、Codex CLI などのテキスト環境でも調査できます。

この教材では、Notepad の本文領域としてよく現れる `Document` と `Edit` を候補にしています。ただし、別アプリで同じ考え方を使う場合は、まず inspection tool または UIA ツリー出力で本物の構造を確認してください。

## 04. 本文領域へキー入力する

次に、フォーカスした本文領域へ文字を入力します。

```powershell
dotnet run --file learn/flaui-rpa/04-type-text.cs
```

成功すると、Notepad の本文に次の文字列が入力されます。

```text
Hello from FlaUI file-based app.
```

また、標準出力には次のような結果が出ます。

```text
Typed text into Notepad. ProcessId=12345
```

### 03 から増えたこと

`04` では、キー入力を扱うための `using` が追加されています。

```csharp
using FlaUI.Core.Input;
```

本文領域を見つけて `Focus()` した後に、`Keyboard.Type` を呼び出します。

```csharp
Keyboard.Type("Hello from FlaUI file-based app.");
```

この操作は、`textArea` に直接値を設定しているわけではありません。現在フォーカスされている UI 要素へ、キーボード入力として文字列を送信しています。

この手順で理解するべきことは、RPA では「対象要素を見つける処理」と「その要素に入力する処理」を分けるという点です。`03` までで入力先を確定し、`04` で初めて入力操作を追加しています。

## 05. Ctrl+S のホットキーを送信する

最後に、文字入力後に `Ctrl+S` を送信します。

```powershell
dotnet run --file learn/flaui-rpa/05-press-hotkey.cs
```

成功すると、Notepad に文字列が入力された後、保存操作が実行されます。未保存の新規ファイルの場合は、保存ダイアログが表示されます。

```text
Sent Ctrl+S to Notepad. ProcessId=12345
```

人手での作業が必要: 保存ダイアログが表示された場合は、手動で閉じてください。

### 04 から増えたこと

`05` では、仮想キーコードを扱うための `using` が追加されています。

```csharp
using FlaUI.Core.WindowsAPI;
```

文字入力の後に、`Ctrl` キーを押している間だけ `S` キーを入力する処理が追加されています。

```csharp
using (Keyboard.Pressing(VirtualKeyShort.CONTROL))
{
    Keyboard.Type(VirtualKeyShort.KEY_S);
}
```

`Keyboard.Pressing(VirtualKeyShort.CONTROL)` は、`using` ブロックの間だけ Ctrl キーを押下状態にします。その中で `Keyboard.Type(VirtualKeyShort.KEY_S)` を実行することで、`Ctrl+S` を送信します。

この手順で理解するべきことは、通常の文字入力とホットキー入力はどちらもキーボード操作ですが、ホットキーでは修飾キーを押している範囲を明確に管理する必要があるという点です。

## 実行に失敗した場合

### Notepad が見つからない

次のようなエラーが出る場合、Notepad のウィンドウが開いていません。

```text
Process with a main window was not found. ProcessName=notepad
```

Notepad を 1 つ起動してから再実行してください。

### Notepad が複数ある

次のようなエラーが出る場合、Notepad のウィンドウが複数開いています。

```text
Multiple processes with main windows were found. ProcessName=notepad, Count=2
```

操作対象を 1 つに決めるため、Notepad のウィンドウを 1 つだけ残して再実行してください。

### 本文領域が見つからない

次のようなエラーが出る場合、Notepad の UI Automation ツリー上で `Document` または `Edit` の要素が見つかっていません。

```text
Notepad text area was not found.
```

この場合は、FlaUInspect などの inspection tool で本文領域の `ControlType` や `AutomationId` を確認します。別の `ControlType` として見えている場合は、`FindTextArea` の検索条件を調整してください。

## 次に試すこと

この教材では、保存ダイアログの操作までは扱いません。次の段階では、以下のような処理を追加できます。

- `FindFirstDescendant` で保存ダイアログ内のファイル名入力欄を探す
- `AutomationId` を使ってボタンや入力欄を安定して取得する
- 調査用スクリプトで UIA ツリーを一覧出力する
- 入力後の本文内容やダイアログ表示を検証する

RPA スクリプトを安定させるには、画面座標ではなく、UI Automation が公開している構造を確認し、その構造に基づいて対象要素を選ぶことが重要です。
