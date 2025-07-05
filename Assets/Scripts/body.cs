using System.Collections.Generic;
using UnityEngine;

public class body : MonoBehaviour
{
    public static body instance;

    // 死体プレハブをインスペクターから設定
    public GameObject deadBodyPrefab;

    // 死体の位置と回転を記憶しておくためのリスト
    private List<Vector3> deadBodyPositions = new List<Vector3>();
    private List<Quaternion> deadBodyRotations = new List<Quaternion>();

    void Awake()
    {
        // シングルトンの実装
        if (instance == null)
        {
            // このインスタンスを唯一のものとして設定
            instance = this;
            // シーンをまたいでもこのオブジェクトを破棄しない
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // すでにインスタンスが存在する場合は、このオブジェクトを破棄する
            Destroy(gameObject);
            return;
        }

        // シーンがロードされたときに呼ばれるメソッドを登録
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // 新しい死体の情報をリストに追加するメソッド
    public void AddDeadBody(Vector3 position, Quaternion rotation)
    {
        deadBodyPositions.Add(position);
        deadBodyRotations.Add(rotation);
    }

    // シーンがロードされたときに実行されるメソッド
    void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        // 記憶しているすべての死体を再生成する
        for (int i = 0; i < deadBodyPositions.Count; i++)
        {
            if (deadBodyPrefab != null)
            {
                Instantiate(deadBodyPrefab, deadBodyPositions[i], deadBodyRotations[i]);
            }
        }
    }
}
