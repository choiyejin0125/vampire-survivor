using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletGenerator : MonoBehaviour
{

    public GameObject bulletPrefab;
    Cinemachine.CinemachineImpulseSource source;


    private void Start()
    {
       // source = GetComponent<Cinemachine.CinemachineImpulseSource>();
    }

    void Update()
    { 
        if(Input.GetMouseButtonDown(0))
        {
            GameObject bullet = Instantiate(bulletPrefab, transform.position, transform.rotation);
            Rigidbody rb = bullet.GetComponent<Rigidbody>();
            rb.AddForce(transform.forward * 2000);

            //source.GenerateImpulse(Camera.main.transform.forward);
            Destroy(bullet, 2f);

        }
        
    }
}
