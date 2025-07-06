using Unity.VisualScripting;
using UnityEngine;

public class Enemy_move : MonoBehaviour
{
    float speed, range;
    Vector3 first_position;

    private void Start()
    {
        speed = 5f; //‘¬“x
        range = 0.5f; //‰Â“®ˆæ
        first_position = transform.position; //‰ŠúˆÊ’u‚Ìİ’è
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player_Bullet")) //’e‚ÆÚG
        {
            Destroy(this.gameObject); //“G‚ğÁ‚·
        }
    }

    private void Update()
    {
        float new_y = first_position.y + Mathf.Sin( Time.time * speed ) * range;
        transform.position = new Vector3(first_position.x, new_y, first_position.z); //ã‰º‰^“®
    }
}
