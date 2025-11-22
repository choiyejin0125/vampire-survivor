using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 10.0f; // 속도  
    private Rigidbody playerRd; // Rigidbody형, 클래스 , 변수명을 줘서 선언
    private AudioSource audioSource;
    public AudioClip cubeClip;
    public AudioClip sphereClip;

    void Start()
    {
        playerRd = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>(); 
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKey(KeyCode.LeftArrow) == true)
        {
            playerRd.AddForce(-speed, 0f, 0f);
        }
        if (Input.GetKey(KeyCode.RightArrow) == true)
        {
            playerRd.AddForce(speed, 0f, 0f);
        }
        if (Input.GetKey(KeyCode.UpArrow) == true)
        {
            playerRd.AddForce(0f, 0f, speed);
        }
        if (Input.GetKey(KeyCode.DownArrow) == true)
        {
            playerRd.AddForce(0f, 0f, -speed);
        }
        if (Input.GetKey(KeyCode.Space) == true)
        {
            playerRd.AddForce(0f, speed, 0f);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.collider.gameObject.CompareTag("cube"))
        {
            Debug.Log("this is cube");
            PlaySound(cubeClip);
        }
        else if (collision.collider.gameObject.CompareTag("sphere"))
        {
            Debug.Log("this is sphere");
            PlaySound(sphereClip);
        }
        else 
        {
            Debug.Log("unknown");
        }
    }

    private void PlaySound(AudioClip audioclip)
    {
        audioSource.PlayOneShot(audioclip);

    }



}
