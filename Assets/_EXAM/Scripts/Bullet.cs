using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    [SerializeField] protected float fireImpulse;
    [field: SerializeField] public Rigidbody2D rb { get; private set; }
    public void Fire()
    {
        //hehe, broken
        rb.AddForce(this.transform.up * fireImpulse, ForceMode2D.Impulse);
    }
    public void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(this.gameObject);
    }
}