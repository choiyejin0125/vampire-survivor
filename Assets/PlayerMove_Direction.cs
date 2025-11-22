using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove_Direction : MonoBehaviour
{
    public float speed = 10f;
    public float rotSpeed = 10f;
    private Rigidbody playerRd;
    private Animator anime;
    Vector3 dir = Vector3.zero; 

    // Start is called before the first frame update
    void Start()
    {
        playerRd = GetComponent<Rigidbody>();
        anime = GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        dir.x = Input.GetAxis("Horizontal");
        dir.z = Input.GetAxis("Vertical");
        dir.Normalize();
        if(dir != Vector3.zero)
        {
            anime.SetBool("isWalking", true);
        }
        else
        {
            anime.SetBool("isWalking", false);
        }
        if(Input.GetMouseButtonDown(0))
        {
            anime.SetTrigger("gun");
        }

    }

    private void FixedUpdate()
    {
        if(dir != Vector3.zero )
        {
            playerRd.MovePosition(this.gameObject.transform.position + dir * speed * Time.fixedDeltaTime);
            Quaternion targetRot = Quaternion.LookRotation(dir, Vector3.up);
            playerRd.MoveRotation(Quaternion.RotateTowards(playerRd.rotation, targetRot, rotSpeed * Time.fixedDeltaTime));
            

        }

        
    }


}
