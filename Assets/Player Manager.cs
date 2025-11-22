using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
  
    public float Speed = 10;
    public float RotSpeed = 200;
    private Animator anime;
    private Rigidbody playerRd;
    private Vector3 dir = Vector3.zero; // 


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
        if (dir != Vector3.zero)
        {
            anime.SetBool("isWalking", true);
        }
        else
        {
            anime.SetBool("isWalking", false);

        }

        if (Input.GetMouseButton(0))
        {
            anime.SetTrigger("gun");
          

        }

    }
    private void FixedUpdate()
    {
        



        if (dir != Vector3.zero)//입력이 들어오면 
        {
            playerRd.MovePosition(this.gameObject.transform.position + dir * Speed * Time.fixedDeltaTime);//현재 위치에서 방향 * 속도 * 시간만큼 이동한 새 위치
            Quaternion targetRot = Quaternion.LookRotation(dir, Vector3.up);
            playerRd.MoveRotation(Quaternion.RotateTowards(playerRd.rotation, targetRot, RotSpeed * Time.fixedDeltaTime));
        }
    }
    
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.gameObject.CompareTag("enemy"))// if (조건): collision.gameobject 상대방 오브젝트 / CompareTag("enemy") Tag가 "enemy"인지 확인
        {
            Destroy(this.gameObject); // 조건에 맞으면 오브젝트 파괴(this.gameobject = Player)
            GameObject gameManager = GameObject.Find("ScoreManager");
            gameManager.GetComponent<ScoreManager>().GameOver();
        }
    }
}

