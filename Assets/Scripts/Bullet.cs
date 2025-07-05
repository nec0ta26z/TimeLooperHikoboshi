using UnityEngine;

public class Bullet : MonoBehaviour
{
    string wall_tag = "wall";

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag(wall_tag)) //•Ç‚ÆÚG
        {
            Destroy(gameObject); //’e‚ğÁ‚·
        }
    }
}
