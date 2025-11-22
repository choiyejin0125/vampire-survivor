using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyEnemy : MonoBehaviour
{
    // Start is called before the first frame update

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.collider.gameObject.CompareTag("bullet"))
        {
            Destroy(this.gameObject);
        }
    }

}
