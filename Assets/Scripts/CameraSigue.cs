using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Camera : MonoBehaviour
{
    public GameObject Prota;

  
    void LateUpdate()
    {
        Vector3 position = transform.position;
        position.x = Prota.transform.position.x;
        position.y = Prota.transform.position.y;

        transform.position = position;
    }
}
