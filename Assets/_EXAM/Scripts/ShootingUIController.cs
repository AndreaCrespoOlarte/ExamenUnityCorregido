using UnityEngine;
using UnityEngine.UI;

public class ShootingUIController : MonoBehaviour
{
    [SerializeField] private Image cooldownBar;
    [SerializeField] private Gradient fillGradient;
    [SerializeField] private ShootingController shootingController;

    // Update is called once per frame
    void Update()
    {
        float t = Mathf.Min(1.0f, shootingController.TimeSinceLastShot / shootingController.ShotCooldown);
        cooldownBar.fillAmount = t;
        cooldownBar.color = fillGradient.Evaluate(t);
    }
}
