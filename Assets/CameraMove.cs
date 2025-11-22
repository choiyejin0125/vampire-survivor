using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    
    public GameObject player;
  
    Vector3 pos = new Vector3(0, 15, -10);

    void LateUpdate()
    {
        if (player == null) return;
        this.gameObject.transform.position = player.transform.position + pos;   
    }
}
