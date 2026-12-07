# 開発仕様

- **ライブ観測・記録・再生**：通信の取得と解析は ToolCore の Windows ライブラリ。画面とレイアウト操作は `avalonia/Network`。記録は機器単位で読み込み、対応する観測ソースを時刻・アドレス・ポート等で照合する。EXEの所有者を断定できない場合は不明として扱う。再生時にパケットは送らない。
- **電文定義**：保存先は EXE の隣の `traffic-definitions`。登録した固定値フィールドを使って識別する。可変長の長さを数値から参照する場合は解決済みの値域を使う。`trafficlab-protocol` JSON の解析・生成、およびコーデックは ToolCore の TrafficLab.Core が担当する。
- **模擬**：起動・制御・編集中の設定はアプリ側、実行は登録された TrafficNode 側。TrafficNode は同梱しない。既存のReleaseダウンロードが使えない場合は EXE のパスを手動登録する。
- **設定・配布**：`settings.json`、`communication-map.json`、`captures` は EXE の隣。配布物にはユーザーの設定・記録・定義は含めない。診断採取ツールは `tool/support-capture` にあり、アプリを起動せずに使用できる。

電文JSONの詳細は [ToolCoreの定義仕様](../../shared/docs/PROTOCOL-JSON.md)。
