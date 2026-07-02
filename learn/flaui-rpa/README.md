# FlaUI RPA 最小チュートリアル

このフォルダーは、C# と FlaUI で RPA スクリプトを書くための最小限の流れを、File-based Apps 形式で順番に試す教材です。

各スクリプトは 1 ファイルで完結しており、`.csproj` は使いません。前のステップの内容を残したまま、少しずつ処理を足していく構成にしています。

詳細な手順とコード差分の説明は [TUTORIAL.md](TUTORIAL.md) を参照してください。

## 前提条件

- Windows
- .NET 10 SDK 以降
- Notepad

人手での作業が必要: `02` 以降を実行する前に、Notepad のウィンドウを 1 つだけ起動してください。

## 実行順

```powershell
dotnet run --file learn/flaui-rpa/01-empty-template.cs
dotnet run --file learn/flaui-rpa/02-activate-notepad-window.cs
dotnet run --file learn/flaui-rpa/03-focus-text-area.cs
dotnet run --file learn/flaui-rpa/04-type-text.cs
dotnet run --file learn/flaui-rpa/05-press-hotkey.cs
```

## 各ステップで増えること

| ファイル | 内容 |
| --- | --- |
| `01-empty-template.cs` | ビルドは通るが RPA 操作はしないテンプレートです。 |
| `02-activate-notepad-window.cs` | Notepad のプロセスを選び、メインウィンドウをアクティブ化します。 |
| `03-focus-text-area.cs` | メインウィンドウ内の本文領域を探し、フォーカスを当てます。 |
| `04-type-text.cs` | フォーカスした本文領域へ文字を入力します。 |
| `05-press-hotkey.cs` | 文字入力後に `Ctrl+S` を送信します。 |

人手での作業が必要: `05` の実行後に保存ダイアログが表示された場合は、手動で閉じてください。

## 失敗したときの見方

- Notepad が起動していない場合、`02` 以降は失敗します。
- Notepad のウィンドウが複数起動している場合、どれを操作するか決められないため失敗します。
- Notepad の UI 構造は Windows の版によって差があります。この教材では本文領域を `Document` または `Edit` として探します。
- 例外発生時は標準エラーとトレースログに例外内容を出力します。

## ビルド確認だけを行う場合

```powershell
dotnet publish learn/flaui-rpa/01-empty-template.cs
dotnet publish learn/flaui-rpa/02-activate-notepad-window.cs
dotnet publish learn/flaui-rpa/03-focus-text-area.cs
dotnet publish learn/flaui-rpa/04-type-text.cs
dotnet publish learn/flaui-rpa/05-press-hotkey.cs
```
