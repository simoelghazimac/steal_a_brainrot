using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FaceCamera : MonoBehaviour
{
    private int frameCounter = 0;
    void Update()
    {
        if(frameCounter%3==0)
        {
            if (Camera.main)
            {
                transform.LookAt(Camera.main.transform.position);
            }
        }
        frameCounter++;
    }
}
