using UnityEngine;

public class Orihime_Attack : MonoBehaviour
{
    public GameObject enemyBulletPrefab;
    float power, interval, offset;
    bool attack = false;
    int n = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        power = 10;
        offset = -1f;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "wall_r") attack = true;
        else if (other.gameObject.tag == "wall_l")
        {
            attack = false;
            Debug.Log("OFF");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (attack)
        {
            interval += Time.deltaTime;
            if (interval >= 0.4)
            {
                Vector3 spawnPosition = transform.position + new Vector3(-0.5f, offset * Mathf.Sin(n * (Mathf.PI) / 3), 0);
                Vector3 directionAwayFromTarget = (spawnPosition - transform.position).normalized; // ターゲットから外側へ向かう方向
                GameObject bullet = Instantiate(enemyBulletPrefab, spawnPosition, Quaternion.LookRotation(directionAwayFromTarget));
                Rigidbody rb = bullet.GetComponent<Rigidbody>();
                rb.AddForce(Vector3.left * power, ForceMode.Impulse);
                interval = 0;
                n++;
            }
            if (n == 6) n = 0;
        }
    }
}
