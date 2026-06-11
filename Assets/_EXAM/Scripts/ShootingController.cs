using UnityEngine;

public class ShootingController : MonoBehaviour
{
    private Camera cam;
    protected Vector2 AimPosition { get; private set; } //relative non-normalized vector THIS--->MOUSE
    [field: SerializeField] public float ShotCooldown { get; private set; } = 0.25f;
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

        //Broken, fix
        temp.transform.position = this.transform.position + (Vector3)AimPosition;
        temp.transform.right = AimPosition; //automatically normalized
        temp.Fire();
        shot.Play();

        TimeSinceLastShot = 0.0f;
    }
    public void FailedShoot()
    {
        invalidShot.Play();
        TimeSinceLastShot = 0.0f;
    }
}
