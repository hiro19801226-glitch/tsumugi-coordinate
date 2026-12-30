# つむぎコーデ帳（Tsumugi Coordinate）

今日のコーデ、ワンクリックでお着替え。

VRChat向けアバター改変で使うUnity Editor拡張です。
衣装・髪型・アクセサリーの表示状態とシェイプキー値を「コーデ」として名前付きで保存し、ワンクリックでその組み合わせに戻せます。

## 対応環境

- Unity 2022.3.22f1（VRChat公式指定バージョン）で動作確認済み
  - 素のUnityプロジェクトと、VRChat SDK 3.10.7 / Modular Avatar 1.20.2 を導入したプロジェクトで確認しました
  - 確認には、VRChat SDK付属のサンプルアバターと、Modular Avatarのコンポーネントを付けた衣装を使いました。配布・販売されているアバター本体での動作は未確認です
- VRChat SDKには依存しません。素のUnityプロジェクトでも動きます
- Editor拡張のみで構成され、アバターにコンポーネントを付けません。アップロード容量やパフォーマンスに影響しません

## 使い方

1. `Assets/tsumugi-tool/Coordinate` フォルダをUnityプロジェクトにインポートします
2. メニュー `Tools > tsumugi-tool > コーデ帳` を開きます
3. アバターのルート（GameObject）を指定します
4. コーデデータを作成し、「現在の状態をコーデとして保存」を押します
5. 一覧から「適用」を押すと、そのコーデの状態に戻ります（Undo対応）

## 注意

- アバタールートには、Hierarchyに配置したアバターを指定してください。Projectウィンドウ内のPrefabを直接指定して適用すると、Prefab本体が書き換わります
- アバターがPrefabインスタンスの場合、適用した変更はPrefabオーバーライドとして記録されます。Prefab本体は変わりません

## 既知の制限

- オブジェクトはルートからの相対パスで特定します。Hierarchyで名前や階層を変更すると、そのオブジェクトは見つからなくなります。適用時に見つからなかったオブジェクトとシェイプキーはConsoleに表示されます
- 同じ階層に同名のオブジェクトが複数ある場合は、最初に見つかったものだけが適用の対象です。2つ目以降の状態は変わりません
- 名前に `/` を含むオブジェクトは復元できません
- コーデの保存後に追加したオブジェクトやシェイプキーは、そのコーデを適用しても変わりません。含めたい場合は「上書き」で保存し直してください
- アバタールート自身の表示状態は記録しません
- Modular Avatarの Blendshape Sync で同期しているシェイプキーは、コーデに別の値を保存していても、適用後は参照元の値になります（Modular Avatarがエディタ上で値を合わせるためです）
- マテリアルの保存・復元には対応していません（v0.2以降の予定）

## 配布用パッケージの作成（開発者向け）

BOOTHなどで配布する `.unitypackage` を作る手順です。

### 1. 書き出し用のプロジェクトを用意する

1. Unity 2022.3.22f1 で新規プロジェクトを作ります。普段使っているプロジェクトは、自分のコーデデータや他のスクリプトが混ざりやすいので使いません
2. このリポジトリの `Assets/tsumugi-tool` フォルダと `Assets/tsumugi-tool.meta` を、プロジェクトの `Assets` にコピーします
   - `.meta` ファイルも必ず一緒にコピーしてください。`.meta` が変わると、旧版を使っている人が更新したときに、保存済みのコーデデータを読めなくなります
3. Consoleにエラーと警告がなく、`Tools > tsumugi-tool > コーデ帳` が開くことを確認します

### 2. 書き出す

1. Projectウィンドウで `Assets/tsumugi-tool/Coordinate` を開き、`Editor` フォルダと `README.txt` の2つをCtrlキーを押しながら選びます
   - `Coordinate` フォルダごと選ぶと、自分のコーデデータ（`Data` フォルダ）も含まれることがあります
2. 選んだものを右クリックし、`Export Package...` を選びます
3. 左下の `Include dependencies` のチェックを外します。オンのままだと、プロジェクト内の無関係なスクリプトが含まれることがあります
4. 一覧のファイルが次の6つだけになっていることを確認します
   - `CoordinateApplier.cs`
   - `CoordinateData.cs`
   - `CoordinateRecorder.cs`
   - `CoordinateWindow.cs`
   - `TsumugiTool.Coordinate.Editor.asmdef`
   - `README.txt`
5. `Export...` を押し、`TsumugiCoordinate_v0.1.unitypackage` のようにバージョンを付けて保存します

### 3. 書き出したファイルを確認する

1. 別の新規プロジェクトを作り、書き出した `.unitypackage` をProjectウィンドウにドラッグ＆ドロップして `Import` を押します
2. Consoleにエラーと警告がないことを確認します
3. コーデ帳を開き、保存・適用・Ctrl+Z が動くことを確認します

## 開発状況

v0.1 開発中。仕様は [docs/spec.md](docs/spec.md) を参照してください。

## ショップ

tsumugi-tool: https://tsumugi-tool.booth.pm/
