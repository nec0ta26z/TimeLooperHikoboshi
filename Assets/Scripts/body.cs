using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DeadBodyData {
    public int id;
    public Vector3 position;
    public Quaternion rotation;
    public bool isActive;
}
public class body : MonoBehaviour
{
    public static body instance;

    // 死体プレハブをインスペクターから設定
    public GameObject deadBodyPrefab;

    private List<DeadBodyData> deadBodyRegistry = new List<DeadBodyData>();
    // 次に割り当てるユニークID
    private static int nextId = 0;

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
    public void RegisterNewDeadBody(Vector3 position, Quaternion rotation)
    {
        var newData = new DeadBodyData
        {
            id = nextId,
            position = position,
            rotation = rotation,
            isActive = true // 最初は必ずアクティブ
        };

        deadBodyRegistry.Add(newData);
        nextId++; // 次のIDを準備
    }

    public void DeactivateDeadBody(int id)
    {
        // リストから該当するIDのデータを検索
        DeadBodyData data = deadBodyRegistry.Find(d => d.id == id);
        if (data != null)
        {
            data.isActive = false;
        }
    }

    // シーンがロードされたときに実行されるメソッド
    void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        // 記憶しているすべての死体を再生成する
        foreach (var data in deadBodyRegistry)
        {
            if (data.isActive)
            {
                // 死体を生成
                GameObject body = Instantiate(deadBodyPrefab, data.position, data.rotation);
                // 生成した死体にIDを設定
                body.GetComponent<Body_controller>().id = data.id;
            }
        }
    }
}
