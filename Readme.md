# 3D障害物避けゲーム

## 概要

このリポジトリは、Unityで作成されたシンプルな3D障害物避けゲームのプロジェクトです。プレイヤーは左右に移動し、奥から流れてくる赤いブロックを避けながら、青い宝石を集めてスコアを競います。

このプロジェクトは、Unityエディタを直接操作することなく、必要なスクリプト、フォルダ構造、基本的なシーン設定を自動で生成する目的で作成されました。

## ゲーム内容

- **プレイヤー**: 左右にのみ移動可能
- **障害物 (赤いキューブ)**: プレイヤーに当たるとゲームオーバー
- **収集物 (青い宝石)**: 取得するとスコアが加算
- **ゴール**: できるだけ多くの宝石を集めてハイスコアを目指す

## フォルダ構造

プロジェクトはUnityの標準的なフォルダ構造に従っています。

```
/unity-gamets
|-- Assets/
|   |-- Materials/      (マテリアル)
|   |   |-- BlueMaterial.mat
|   |   `-- RedMaterial.mat
|   |-- Prefabs/        (プレハブ)
|   |   |-- Collectible.prefab
|   |   `-- Obstacle.prefab
|   |-- Scenes/         (シーン)
|   |   `-- GameScene.unity
|   `-- Scripts/        (C#スクリプト)
|       |-- GameManager.cs
|       |-- MoveForward.cs
|       |-- ObjectSpawner.cs
|       |-- PlayerController.cs
|       `-- RotateObject.cs
|-- ProjectSettings/    (プロジェクト設定)
`-- Readme.md
```

## Unityエディタで遊ぶための最短手順

このプロジェクトをUnityで開いた後、以下の手順で設定を行うことで、すぐにゲームをプレイできます。

### 1. プロジェクトを開く

Unity Hubを起動し、「リストに追加」から `/path/to/unity-gamets` フォルダを選択してプロジェクトを開きます。

### 2. ゲームシーンを開く

`Assets/Scenes/` フォルダにある `GameScene` をダブルクリックして、シーンをエディタで開きます。

### 3. プレハブとマテリアルの設定

最初に、プレハブに正しいマテリアルを割り当てます。

1.  `Assets/Prefabs/` フォルダの `Obstacle` プレハブを選択します。
2.  Inspectorウィンドウの `Mesh Renderer` コンポーネント内にある `Materials` の `Element 0` に、`Assets/Materials/` フォルダから `RedMaterial` をドラッグ＆ドロップします。
3.  同様に、`Collectible` プレハブを選択し、`Mesh Renderer` の `Materials` に `BlueMaterial` をドラッグ＆ドロップします。

### 4. シーン内のオブジェクト設定

次に、シーン内の各オブジェクトに必要なコンポーネントやプレハブを割り当てます。

#### ObjectSpawnerの設定

1.  Hierarchyウィンドウで `ObjectSpawner` ゲームオブジェクトを選択します。
2.  Inspectorウィンドウに `Object Spawner (Script)` コンポーネントが表示されます。
3.  `Obstacle Prefab` フィールドに、`Assets/Prefabs/` フォルダから `Obstacle` プレハブをドラッグ＆ドロップします。
4.  `Collectible Prefab` フィールドに、`Assets/Prefabs/` フォルダから `Collectible` プレハブをドラッグ＆ドロップします。

#### GameManagerの設定

1.  Hierarchyウィンドウで `GameManager` ゲームオブジェクトを選択します。
2.  Inspectorウィンドウの `Game Manager (Script)` コンポーネントに必要なUI要素を割り当てます。
3.  `Score Text` フィールドに、Hierarchyウィンドウの `Canvas > ScoreText` をドラッグ＆ドロップします。
4.  `Game Over Panel` フィールドに、Hierarchyウィンドウの `Canvas > GameOverPanel` をドラッグ＆ドロップします。
5.  `Final Score Text` フィールドに、Hierarchyウィンドウの `Canvas > GameOverPanel > FinalScoreText` をドラッグ＆ドロップします。

### 5. ゲームの実行

すべての設定が完了したら、Unityエディタ上部の中央にある **再生ボタン (▶)** をクリックしてゲームを開始します。

- **操作方法**: `A`/`D`キー または `←`/`→`キーでプレイヤーを左右に移動します。

これで、障害物避けゲームをお楽しみいただけます！
