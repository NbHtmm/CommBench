# 通信マップ・メッセージ定義・通信模擬

Windows x64 と .NET 10 SDK。共有コードは shared サブモジュールでコミットを固定します。

    git submodule update --init
    dotnet build Kawattayo.Communication.csproj -c Release
    dotnet publish Kawattayo.Communication.csproj -c Release -r win-x64 -p:PublishAot=true -p:KawattayoLocalRestore=true -o build/publish

配布時はアプリごとに別のフォルダーへ置いてください。設定・データは実行ファイルの隣に保存します。
