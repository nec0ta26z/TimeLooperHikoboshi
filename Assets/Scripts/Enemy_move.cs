using Unity.VisualScripting;
using UnityEngine;

public class Enemy_move : MonoBehaviour
{
    float speed, range;
    Vector3 first_position;

    private void Start()
    {
        speed = 5f; //速度
        range = 0.5f; //可動域
        first_position = transform.position; //初期位置の設定
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player_Bullet")) //弾と接触
        {
            Destroy(this.gameObject); //敵を消す


            //銃を撃った時の音
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayEnemyDieSE();
                Debug.Log("敵が死んだ音");
            }
            else
            {
                Debug.LogWarning("オーディオマネージャーのインスタンスが見つからない");
            }
        }
    }

    private void Update()
    {
        float new_y = first_position.y + Mathf.Sin( Time.time * speed ) * range;
        transform.position = new Vector3(first_position.x, new_y, first_position.z); //上下運動
    }
}
