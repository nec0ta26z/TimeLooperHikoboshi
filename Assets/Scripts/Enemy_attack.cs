using Unity.VisualScripting;
using UnityEngine;

public class Enemy_attack : MonoBehaviour
{
    public GameObject Prehub_bullet;
    float power, interval, offset;

    private void Start()
    {
        power = 10f; //弾速
        offset = 1f; //オフセット
    }

    void Update()
    {
        interval += Time.deltaTime;
        if (interval >= 2) //周期
        {
            for (int i=1; i<6; i++) Invoke("Gun", i/10f);
            interval = 0;
        }
    }

    public void Gun()
    {
        Vector3 spawnPosition = transform.position + transform.right * -offset;
        GameObject bullet = Instantiate(Prehub_bullet, spawnPosition, Quaternion.identity); //初期位置の設定
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.AddForce(Vector3.left * power, ForceMode.Impulse); //左へ加速させる
    }
}
