using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// プレイヤーイメージの色の返納を行うクラス
/// </summary>
public class PlayerColor : MonoBehaviour
{
    [Header("プレイヤーとなるイメージ")]
    [SerializeField] private Image playerImage = null;

    /// <summary>
    /// プレイヤーイメージの色の変更を行うメソッド
    /// </summary>
    public void ChangeColor(Color color)
    {
        // プレイヤーイメージの色の変更
        playerImage.color = color;
    }

}
