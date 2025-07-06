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

    private void addDeadCount()
    {
        deadCount++;
    }

    private void addBulletAmount()
    {
        bulletAmount++;
    }

    private void updateFromGoal()
    {
        if (!isGoal)
        {
            fromGoal = Goal.transform.position.x - transform.position.x;
            Debug.Log(fromGoal);
        }
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }


    private void Update()
    {
        transform.Translate(transform.right * 2f * Time.deltaTime);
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
        if (collision.gameObject.tag == "Enemy_Bullet")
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

        if (other.gameObject.tag == "Body")
        {
            Debug.Log("Got body");
            addBulletAmount();
            Debug.Log(bulletAmount);
        }
        else if (other.gameObject.tag == "Goal")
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
