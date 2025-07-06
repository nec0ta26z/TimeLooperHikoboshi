using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ToGoSelectScene : MonoBehaviour
{
    // シーンをロードするまでの遅延時間
    public float sceneLoadDelay = 0.3f; // ここで遅延時間を設定します

    public void OnClickToButton()
    {
        // ボタンを押したときの音を再生
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonSE();
            Debug.Log("ボタンを押したときの音を再生しました。");
        }
        else
        {
            Debug.LogWarning("オーディオマネージャーのインスタンスが見つからないため、音は再生されません。");
        }

        // 指定した時間後にシーンをロードするメソッドを呼び出す
        // Invoke("メソッド名", 遅延時間);
        Invoke("LoadGameScene", sceneLoadDelay);
    }

    // Invokeによって呼び出される、シーンをロードするメソッド
    private void LoadGameScene()
    {
        SceneManager.LoadScene("Game");
    }
}