using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraScript : MonoBehaviour
{
    void Start()
    {
        Camera.main.transform.position = new Vector3(0f, 0f, Camera.main.transform.position.z);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

}
