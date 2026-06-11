using UnityEngine;

public class Movement {
    private KeyCode[] movementKeys;
    private Vector2[] movementVectors;
    private Vector2 moveDirection = Vector2.zero;
    public Vector2 MovementVector { get { return moveDirection * movementStrength; } }
    public float movementStrength;
    public Movement()
    {
        moveDirection = Vector2.zero;
        movementKeys = new KeyCode[4] { KeyCode.W, KeyCode.A, KeyCode.S, KeyCode.D };
        movementVectors = new Vector2[4] { Vector2.up, Vector2.left, Vector2.down, Vector2.right };
    }
    public void Update(float dt)
    {
        moveDirection = Vector2.zero;
        for (int i = 0; i < movementKeys.Length; i++)
        {
            if (Input.GetKey(movementKeys[i]))
                moveDirection += movementVectors[i];
        }
    }
}

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    public Movement movement { get; private set; } = new Movement();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = this.GetComponent<Rigidbody2D>();
        movement.movementStrength = 10.0f;
    }

    // Update is called once per frame
    void Update()
    {
        movement.Update(Time.deltaTime);
    }

    private void FixedUpdate()
    {
        rb.AddForce(movement.MovementVector);
    }
}
