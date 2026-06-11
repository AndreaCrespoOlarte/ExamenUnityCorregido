using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    [SerializeField] protected float fireImpulse;
    [field: SerializeField] public Rigidbody2D rb { get; private set; }

    private void Start()
    {
        Destroy(gameObject, 2f); 
    }

    public void Fire()
    {
        //hehe, broken
        rb.AddForce(this.transform.up * fireImpulse, ForceMode2D.Impulse);
    }
}