using UnityEngine;

public class BillBoard : MonoBehaviour
{
    void LateUpdate()
    {
        if (Camera.main)
            transform.LookAt(Camera.main.transform);
    }
}