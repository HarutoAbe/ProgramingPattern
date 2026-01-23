using TMPro;
using UnityEngine;

/// <summary>
/// プレイヤーの名前表示の変更を行うクラス
/// </summary>
public class PlayerName : MonoBehaviour
{
    [Header("プレイヤー名テキストフィールド")]
    [SerializeField] private TMP_Text playerNameTextField = null;

    /// <summary>
    /// プレイヤーの名前を設定するメソッド
    /// </summary>
    public void SetPlayerName(string name)
    {
        // テキスト内に名前を設定
        playerNameTextField.text = name;
    }
}
