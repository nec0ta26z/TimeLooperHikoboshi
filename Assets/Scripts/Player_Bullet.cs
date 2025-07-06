using UnityEngine;

public class Player_Bullet : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("MainCamera")) //•Ç‚ÆÚG
        {
            Destroy(this.gameObject); //’e‚ğÁ‚·
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Body")) //€‘Ì‚ÆÚG
        {
            Destroy(this.gameObject); //’e‚ğÁ‚·
        }
        else if (other.gameObject.CompareTag("Enemy")) //“G‚ÆÚG
        {
            Destroy(this.gameObject); //’e‚ğÁ‚·
        }
    }
}
