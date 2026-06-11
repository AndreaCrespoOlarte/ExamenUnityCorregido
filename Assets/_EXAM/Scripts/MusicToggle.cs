using UnityEngine;
using UnityEngine.Audio;

public class MusicToggle : MonoBehaviour
{
    private bool toggled = false;
    [SerializeField] private AudioMixer targetMixer;
    [SerializeField] private string parameter;
    // Update is called once per frame
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.rigidbody?.GetComponent<Bullet>() != null)
        {
            toggled = !toggled;
            targetMixer.SetFloat(parameter, toggled ? -80f : 0f);
        }
    }
}
