using UnityEngine;

public class Bullet : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("MainCamera")) //•Ç‚ÆÚG
        {
            
            Destroy(this.gameObject); //’e‚ğÁ‚·
        }
    }
}
