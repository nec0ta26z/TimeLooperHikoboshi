using JetBrains.Annotations;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy_attack : MonoBehaviour
{
    public GameObject Prehub_bullet;
    float power, interval = 2, offset;
    public bool attack = false;
    public int attackMode = 0;
    int n = 0;
    public float initialSpeed = 10f;    // 初期の速さ
    public float turnDelay = 1f;        // 方向転換するまでの時間 (秒)
    public float turnAngle = 45f;

    private void Start()
    {
        power = 10f;
        offset = -1f;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("wall_r"))
        {
            attack = true;
        }
        else if (other.CompareTag("wall_l"))
        {
            attack = false;
        }
    }

    void Update()
    {
        if (attack == true)
        {
            switch (attackMode)
            {
                case 0:
                    interval += Time.deltaTime;
                    if (interval >= 2) //����
                    {
                        for (int i = 1; i < 6; i++) Invoke("Gun_1", i / 10f);
                        interval = 0;
                    }
                    break;
                case 1:
                    interval += Time.deltaTime;
                    if (interval >= 1)
                    {
                        for (n = 0; n < 12; n++) Gun_2();
                        interval = 0;
                    }
                    break;
                case 2:
                    interval += Time.deltaTime;
                    if (interval >= 2)
                    {
                        Gun_3();
                        interval = 0;
                    }
                    break;
            }
        }
    }

    public void Gun_1()
    {
        Vector3 spawnPosition = transform.position + transform.right * -offset;
        GameObject bullet = Instantiate(Prehub_bullet, spawnPosition, Quaternion.identity);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.AddForce(Vector3.left * power, ForceMode.Impulse);
    }
    public void Gun_2()
    {
        Vector3 spawnPosition = transform.position + new Vector3(offset * Mathf.Cos(n * (Mathf.PI) / 6), offset * Mathf.Sin(n * (Mathf.PI) / 6), 0);
        Vector3 directionAwayFromTarget = (spawnPosition - transform.position).normalized;
        GameObject bullet = Instantiate(Prehub_bullet, spawnPosition, Quaternion.LookRotation(directionAwayFromTarget));
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.AddForce(directionAwayFromTarget * power, ForceMode.Impulse);
    }
    public void Gun_3()
    {
        Vector3 spawnPosition = transform.position;
        GameObject newProjectile = Instantiate(Prehub_bullet, spawnPosition, Quaternion.identity);
        Rigidbody rb = newProjectile.GetComponent<Rigidbody>();
        rb.linearVelocity = Vector3.left * initialSpeed;

        StartCoroutine(ChangeDirectionAfterDelay(rb, initialSpeed, turnDelay, turnAngle));

        Destroy(newProjectile, 10f);
    }

    IEnumerator ChangeDirectionAfterDelay(Rigidbody rb, float speed, float delay, float angle)
    {
        yield return new WaitForSeconds(delay);
        if (Prehub_bullet == null)
        {
            Debug.LogWarning("方向転換しようとした弾丸が既に破棄されています。", this);
            yield break; // 既に破棄されている場合はコルーチンを終了
        }

        Rigidbody rbg = Prehub_bullet.GetComponent<Rigidbody>();
        if (rbg == null) // Rigidbodyがオブジェクトから外された、または取得できなかった場合
        {
            Debug.LogWarning("弾丸からRigidbodyを取得できませんでした。既に破棄されているか、コンポーネントがありません。", Prehub_bullet);
            yield break;
        }
        float angleInRadians = angle * Mathf.Deg2Rad;
        float horizontalComponent = speed * Mathf.Cos(angleInRadians);
        float verticalComponent = speed * Mathf.Sin(angleInRadians);
        Vector3 newDirection = (Vector3.left * horizontalComponent) + (Vector3.up * verticalComponent);
        rb.linearVelocity = newDirection;
        if (newDirection != Vector3.zero)
        {
            rbg.transform.rotation = Quaternion.LookRotation(newDirection);
        }
    }
}
