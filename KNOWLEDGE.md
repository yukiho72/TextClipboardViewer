# 知見

## 2026-12-12 表示されているテキストがCtrl+Vで貼れないことがある

- 事象: アプリにテキストが表示されているのに、Ctrl+V で貼り付けられない／別の内容が貼られる。
- 原因: このアプリの表示は「コピーされた瞬間に取得したテキストのスナップショット」で、クリップボードの実体とは独立。実体が (1) テキスト以外（画像・ファイル等。`Clipboard.ContainsText()` が false になり表示は据え置き）、(2) コピー元を閉じて遅延レンダリングの実体が消えた、(3) 他プロセスがロックして取得失敗、(4) 空にされた、のいずれかになると、表示だけが取り残される。アプリは貼り付けには関与しない。
- 対処・結論: 「表示中のテキストでクリップボードを更新」メニュー（トレイ／ウィンドウ右クリック）を追加。`_lastCopiedText`（実コピー時のテキスト）を `ClipboardMonitor.TryWrite` で書き戻し、実体をプレーンテキストで確定し直す。アプリのバグではなくWindowsのクリップボード仕様が主因。

## 2026-10-29 再起動でウィンドウが画面外に出て見えなくなる

- 事象: 起動しているのにウィンドウが見えない。実測で第2モニター最下部のほぼ画面外にあった。
- 原因: `OnLocationChanged`/`OnRenderSizeChanged` での無差別保存が、PerMonitorV2 のDPI遷移中の過渡的な座標/サイズを拾い、位置が画面外へドリフト。さらに画面外補正が無かった。物理pxで `SetWindowPos` する方式は、DPI仮想化で値が非対称にずれる（指定320が256になる等）。
- 対処・結論: 保存は移動/リサイズ完了時（WM_EXITSIZEMOVE・DragMove完了）のみ。復元は OnSourceInitialized で WPF の Left/Top/Width/Height（DIP）で行う。`EnsureVisibleBounds`（純粋関数・ユニットテスト）で作業領域との可視割合が半分未満なら主モニタへ戻す。

## 2026-07 ビルドが MSB3021 で失敗する

- 事象: `dotnet build` が「ファイルをコピーできません」で失敗。
- 原因: 常駐アプリ `TextClipboardViewer.exe` が起動中で出力DLLをロックしている。
- 対処・結論: ビルド前に `Get-Process TextClipboardViewer -ErrorAction Ignore | Stop-Process -Force`。`scripts/release.ps1` は停止処理を内蔵。

## 2026-07 トレイメニューの文言が言語切替に追従しない

- 事象: 言語を切り替えてもタスクトレイのメニュー文言が変わらない。
- 原因: トレイメニューは WinForms(`ContextMenuStrip`) のため、WPF の `DynamicResource` が効かない。
- 対処・結論: `App.xaml.cs` で `AppSettings.Language` の `PropertyChanged` を購読し、各項目の `Text` を手動で差し替える。トレイに項目を足したらこの同期処理にも追加すること。
