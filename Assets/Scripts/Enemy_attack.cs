using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy_attack : MonoBehaviour
{
    public GameObject Prehub_bullet;
    float power, interval, offset;
    bool attack=false;
    public int attackMode = 0;
    int n = 0;

    private void Start()
    {
        power = 10f; //弾速
        offset = -1f; //オフセット
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("wall_r"))
        {
            attack = true;
        }
        else if(other.CompareTag("wall_l"))
        {
            attack = false;
        }
    }

    void Update()
    {
        if (attack==true)
        {
            switch (attackMode)
            {
                case 0:
                    interval += Time.deltaTime;
                    if (interval >= 2) //周期
                    {
                        for (int i = 1; i < 6; i++) Invoke("Gun", i / 10f);
                        interval = 0;
                    }
                    break;
                case 1:
                    interval += Time.deltaTime;
                    if (interval >= 0.5)
                    {
                        for (n = 0; n < 12; n++)
                        {
                            Vector3 spawnPosition = transform.position + new Vector3(offset * Mathf.Cos(n * (Mathf.PI) / 6), offset * Mathf.Sin(n * (Mathf.PI) / 6), 0);
                            Vector3 directionAwayFromTarget = (spawnPosition - transform.position).normalized; // ターゲットから外側へ向かう方向
                            GameObject bullet = Instantiate(Prehub_bullet, spawnPosition, Quaternion.LookRotation(directionAwayFromTarget));
                            Rigidbody rb = bullet.GetComponent<Rigidbody>();
                            rb.AddForce(directionAwayFromTarget * power, ForceMode.Impulse);
                            interval = 0;
                        }
                    }
                    break;
            }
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
