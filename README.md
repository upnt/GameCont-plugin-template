# GameCont プラグインのひな形

[GameCont](https://github.com/upnt/GameCont) のプラグインを作るためのひな形です。「Use this template」から、公開のリポジトリを作ってください。

## 最初に変えるところ

1. `src/plugin.json` の `id`、`name`、`description`、`author`（あなたの GitHub のユーザー名）
2. `src/GameCont.Plugin.Example.csproj` の名前と、`plugin.json` の `assembly`（`<プロジェクト名>.dll`）
3. `src/ExampleScanner.cs`（[作り方と例](https://upnt.github.io/GameCont/articles/extending.html)）
4. この README と、`LICENSE` の追加（zip にも入ります）

## 試す

.NET 10 SDK が必要です。できたプラグインは、GameCont v0.3.0 以降で動きます。

```powershell
dotnet build src -c Release -t:PackPlugin   # artifacts/ に zip を作る
```

GameCont の「プラグイン」→「ファイルから追加...」で zip を選びます。テストは `tests/` にプロジェクトを作ると、CI でも実行されます。

## 公開する

1. `src/plugin.json` の `version` と同じ番号のタグ（`v1.0.0`）を push します。zip が Release に載ります。
2. [GameCont-plugins](https://github.com/upnt/GameCont-plugins) に PR を出します。確認が済むと、アプリの一覧に載ります。
