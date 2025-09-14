using UnityEngine;

public class CameraRotate :MonoBehaviour
{
    public float rotationAngel = 30f;

    void Update()
    {
        transform.Rotate(Vector3.up * rotationAngel * Time.deltaTime);
    }
}
