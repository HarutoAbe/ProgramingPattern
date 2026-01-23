using UnityEngine;

/// <summary>
/// ゲーム内UIの管理クラス
/// </summary>
public class InGameUIManager : SingletonMonoBehaviour<InGameUIManager>
{
    // 基本的に特定の処理をこの場ではおこなわず、各クラスに処理を任せるような存在
    // 先生はGameManagerとUIManagerを作るよう推奨
    // マネージャークラスもわける
    // ラッパークラス的な役割を持つ
    // クラスの切り分けが大事
    // 同じようなものでも、ちゃんとわけてクラスを作る
    // モンスターハンターのプレイヤー周りの処理もクラスを細かくわける
    // とにかく、一つのスクリプトに書いて、わかりづらくしてはいけないのでわけていく


    [Header("プレイヤーカラークラス")]
    [SerializeField] private PlayerColor playerColor = null;

    [Header("プレイヤー名クラス")]
    [SerializeField] private PlayerName playerName = null;

    /// <summary>
    /// プレイヤーの色を変更する
    /// </summary>
    public void ChangeColor(Color color)
    {
        // プレイヤーカラークラスに処理を任せる
        playerColor.ChangeColor(color);
    }

    /// <summary>
    /// プレイヤー名の変更
    /// </summary>
    public void SetPlayerName(string name)
    {
        // プレイヤー名クラスに処理を任せる
        playerName.SetPlayerName(name);
    }
}
