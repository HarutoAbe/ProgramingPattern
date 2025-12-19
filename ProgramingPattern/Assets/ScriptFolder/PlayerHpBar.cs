using UnityEngine;

// thisはinstance

/// <summary>
/// プレイヤーHPバークラス
/// </summary>
public class PlayerHpBar : MonoBehaviour, IDamage
{
    [Header("Playerクラス")]
    [SerializeField] private Player player = null;

    /// <summary>
    /// 初期化
    /// </summary>
    private void Start()
    {
        // オブザーバー登録
        // 暗黙的キャストをしている
        // 明示的キャストにした方がいい場面もある
        player.AddDamageObserver(this);
    }

    /// <summary>
    /// ダメージ処理
    /// </summary>
    public void Damage(int currentHp)
    {
        Debug.Log("ダメージバー変更");
    }
}
