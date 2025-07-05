using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player_attack : MonoBehaviour
{
    public GameObject Prehub_bullet;
    float power, offset;
    bool isSpawning = false;

    private void Start()
    {
        power = 10f; //弾速
        offset = 1f; //オフセット
    }

    void Update()
    {
        var key = Keyboard.current;
        if (key.spaceKey.wasPressedThisFrame)
        {
            if (isSpawning)
            {
                CancelInvoke("Gun"); // 指定したメソッドのInvokeRepeatingを停止
                isSpawning = false;
            }
            else
            {
                InvokeRepeating("Gun", 0f, 0.3f); // 0秒後に開始し、その後0.3秒ごとに繰り返す
                isSpawning = true;
            }
        }
    }

    public void Gun()
    {
        Vector3 spawnPosition = transform.position + transform.right * offset;
        GameObject bullet = Instantiate(Prehub_bullet, spawnPosition, Quaternion.identity); //初期位置の設定
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.AddForce(Vector3.right * power, ForceMode.Impulse); //左へ加速させる
    }
}
