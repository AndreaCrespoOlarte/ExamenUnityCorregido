using UnityEngine;

public class SImpleRotatingBehaviour : MonoBehaviour
{
    [SerializeField] private float rotationRate = 10.0f;

    // Update is called once per frame
    void Update()
    {
        this.transform.rotation *= Quaternion.Euler(Vector3.forward * rotationRate * Time.deltaTime);
    }
}
