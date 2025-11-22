using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyPlayer : MonoBehaviour
{
    // Start is called before the first frame update
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.gameObject.CompareTag("enemy"))// if (조건): collision.gameobject 상대방 오브젝트 / CompareTag("enemy") Tag가 "enemy"인지 확인
        {
            Destroy(this.gameObject); // 조건에 맞으면 오브젝트 파괴(this.gameobject = Player)
        }
    }
}