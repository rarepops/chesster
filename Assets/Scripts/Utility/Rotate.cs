using UnityEngine;
using System.Collections;

public class Rotate : MonoBehaviour
{
    public float speedX;
    public float speedY;
    public float speedZ;

    void Update ()
    {
        transform.Rotate(Vector3.right, speedX * Time.deltaTime);
        transform.Rotate(Vector3.up, speedY * Time.deltaTime);
        transform.Rotate(Vector3.forward, speedZ * Time.deltaTime);
    }
}
