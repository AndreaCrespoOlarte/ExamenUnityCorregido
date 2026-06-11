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
        //Cambiar de this.transform.up a this.transform.right
        rb.AddForce(this.transform.right * fireImpulse, ForceMode2D.Impulse);
    }
}