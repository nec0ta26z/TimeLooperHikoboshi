using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player_attack : MonoBehaviour
{
    public GameObject Prehub_bullet;
    float power, offset, interval;

    private void Start()
    {
        power = 10f; //弾速
        offset = 1f; //オフセット
    }

    void Update()
    {
        var key = Keyboard.current;
        if (key.spaceKey.isPressed)
        {
            interval += Time.deltaTime;
            if (interval >= 0.3f) //周期
            {
                Gun();
                interval = 0;
            }
        }
    }

    public void Gun()
    {
        Vector3 spawnPosition = transform.position + transform.right * offset;
        GameObject bullet = Instantiate(Prehub_bullet, spawnPosition, Quaternion.identity); //初期位置の設定
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.AddForce(Vector3.right * power, ForceMode.Impulse); //左へ加速させる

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
