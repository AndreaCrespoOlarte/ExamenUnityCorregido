using UnityEngine;

public class ShootingController : MonoBehaviour
{
    private Camera cam;
    protected Vector2 AimPosition { get; private set; } //relative non-normalized vector THIS--->MOUSE
    [field: SerializeField] public float ShotCooldown { get; private set; } = 0.25f;

    [field: SerializeField] public Rigidbody2D rb { get; private set; }
    public float TimeSinceLastShot { get; private set; }
    public bool CanShoot { get { return TimeSinceLastShot > ShotCooldown; } }
    
    [field: SerializeField] public GameObject bullet { get; private set; }

    [SerializeField] private AudioSource shot;
    [SerializeField] private AudioSource invalidShot;

    public void Start()
    {
        cam = Camera.main; // <- Útil per trobar la càmera principal
    }

    public void Update()
    {
        //transformació de la posició del mouse per pantalla a posiicó del joc
        Vector3 mouseWorldPos = cam.ScreenToWorldPoint(Input.mousePosition);
        AimPosition = (Vector2)(mouseWorldPos - this.transform.position);

        TimeSinceLastShot += Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.Mouse0)){
            if (CanShoot)
                Shoot();
            else
                FailedShoot();
        }
    }
    public void Shoot()
    {
        Bullet temp = Instantiate(bullet, null).GetComponent<Bullet>();

        // 1. Conseguimos la dirección normalizada (longitud = 1)
        Vector3 aimDirection = ((Vector3)AimPosition).normalized;

        // 2. Posicionamos la bala: posición del jugador + (dirección * 2 unidades)
        temp.transform.position = this.transform.position + (aimDirection * 2f);

        // 3. Orientamos la bala hacia donde apunta el vector
        temp.transform.right = aimDirection;

        KnockBack(); 

        temp.Fire();
        shot.Play();

        TimeSinceLastShot = 0.0f;
    }

    public void FailedShoot()
    {
        invalidShot.Play();
        TimeSinceLastShot = 0.0f;
    }

    public void KnockBack()
    {
        rb.AddForce(-((Vector3)AimPosition).normalized, ForceMode2D.Impulse);
    }
}
