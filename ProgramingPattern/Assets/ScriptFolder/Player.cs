using UnityEngine;
using System.Collections.Generic;

// Observerは観察者という意味
// 疎結合方式になる
// 機能が分かれているため、デバッグが楽
// 1つ1つのクラスが短くなる
// 複数のクラスにわけて処理を実行できるので、役割分担ができてソースが見やすくなる
// エラーの原因もすぐに見つかる可能性がある


/// <summary>
/// ダメージオブザーバー用インターフェース
/// </summary>
public interface IDamage
{
    void Damage(int currentHp);
}

/// <summary>
/// プレイヤー基本クラス
/// </summary>
public class Player : MonoBehaviour
{
    // ダメージメソッド呼び出し用オブザーバー
    //　interfaceをリストにしているのは、メソッドのみを呼び出すため（クラスでリストを作ると、.transformが機能してしまう）　
    private List<IDamage> damageObserver = new List<IDamage>();

    // プレイヤーHP
    private int hp = 0;

    /// <summary>
    /// 初期化
    /// </summary>
    private void Start()
    {
        hp = 50;
    }

    /// <summary>
    ///  ダメージオブザーバーの追加
    /// </summary>
    public void AddDamageObserver(IDamage iDamage)
    {
        damageObserver.Add(iDamage);
    }

    /// <summary>
    /// 更新
    /// </summary>
    private void Update()
    {
        // テスト: Dキーでダメージを受ける
        if (Input.GetKeyDown(KeyCode.D))
        {
            // 仮で10ダメージを入れる形にする
            ReceiveDamage(10);
        }
    }

    /// <summary>
    /// ダメージを受けた時の処理
    /// </summary>
    private void ReceiveDamage(int damage)
    {
        foreach (var observer in damageObserver)
        {
            // ダメージを受ける
            observer.Damage(damage);
        }
    }
}
