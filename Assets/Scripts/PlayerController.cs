using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public Vector3 up = new Vector3(0, 3f, 0);
    public Vector3 front = new Vector3(3f, 0, 0);
    public GameObject bodyPrefab;
    public GameObject Goal;
    Rigidbody rb;
    public static int bulletAmount = 1;
    public static int deadCount = 0;
    public static float fromGoal;
    public bool isGoal = false;
    Quaternion initialRotation;

    private void addDeadCount() //死んだ回数
    {
        deadCount++;

    }

    private void addBulletAmount() //銃の数
    {
        bulletAmount++;
    }

    private void updateFromGoal() //ゴールまでの距離
    {
        if (!isGoal)
        {
            fromGoal = Goal.transform.position.x - transform.position.x;
            //Debug.Log(fromGoal);
        }
    }

    private void Start()
    {
        initialRotation = transform.rotation; //回転情報
        rb = GetComponent<Rigidbody>();
    }


    private void Update()
    {
        transform.rotation = initialRotation;
        transform.Translate(Vector3.right * 2f * Time.deltaTime, Space.World);
        // 現在のオブジェクトの位置を取得
        Vector3 currentPosition = transform.position;

        // Z座標を固定したい値に上書き
        currentPosition.z = 5;

        // 更新された位置をオブジェクトに適用
        transform.position = currentPosition;
        var key = Keyboard.current;
            if (key.wKey.wasPressedThisFrame)
            {
                rb.AddForce(up);
            }
            if (key.sKey.wasPressedThisFrame)
            {
                rb.AddForce(-up);
            }
            if (key.dKey.wasPressedThisFrame)
            {
                rb.AddForce(front);
            }
            if (key.aKey.wasPressedThisFrame)
            {
                rb.AddForce(-front);
            }

        if (key.wKey.wasReleasedThisFrame || key.sKey.wasReleasedThisFrame) rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, 0);
        if (key.dKey.wasReleasedThisFrame || key.aKey.wasReleasedThisFrame) rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);

        if (Goal != null)
        {
            updateFromGoal();
        }
        else if (Goal == null)
        {
            fromGoal = 0;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Enemy_Bullet") //敵の弾に当たったら死ぬ
        {
            Debug.Log("hit");

            Vector3 here = this.transform.position;

            if (body.instance != null)
            {
                body.instance.RegisterNewDeadBody(transform.position, transform.rotation);
            }
            addDeadCount();
            Debug.Log(deadCount);
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
    private void OnTriggerEnter(Collider other)
    {

        if (other.gameObject.tag == "Body") //死体を拾う
        {
            Debug.Log("Got body");
            addBulletAmount();
            Debug.Log(bulletAmount);
        }
        else if (other.gameObject.tag == "Goal") //ゴールに到達する
        {
            if (!isGoal)
            {
                Debug.Log("Goal");
                isGoal = true;
                SceneManager.LoadScene("Result");
            }            
        }
    }



}
