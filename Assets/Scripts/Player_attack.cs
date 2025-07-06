using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player_attack : MonoBehaviour
{
    public GameObject Prehub_bullet;
    float power, offset, interval;
    int n;
    public Transform player;      // ★ターゲットとなる別のオブジェクト（Inspectorで設定）


    private void Start()
    {
        power = 10f; //弾速
        offset = 1f; //オフセット(半径)
    }

    void Update()
    {
        n = PlayerController.bulletAmount;
        var key = Keyboard.current;
        if (key.spaceKey.isPressed)
        {
            interval += Time.deltaTime;
            if (interval >= 0.3f) //周期
            {
                for (int i = 0; i < n; i++)
                {
                    Gun(i);

                }
                interval = 0;
            }
        }
        else interval = 0.3f;
    }

    public void Gun(int n)
    {
        Vector3 spawnPosition = transform.position + new Vector3(offset*Mathf.Cos(n*(Mathf.PI)/6), offset * Mathf.Sin(n * (Mathf.PI) / 6), 0);
        Vector3 directionAwayFromTarget = (spawnPosition - player.position).normalized; // ターゲットから外側へ向かう方向
        GameObject bullet = Instantiate(Prehub_bullet, spawnPosition, Quaternion.LookRotation(directionAwayFromTarget));
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.AddForce(directionAwayFromTarget * power, ForceMode.Impulse); //左へ加速させる

        //銃を撃った時の音
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayGunSE();
            Debug.Log("銃の音");
        }
        else
        {
            Debug.LogWarning("オーディオマネージャーのインスタンスが見つからない");
        }

    }
}
