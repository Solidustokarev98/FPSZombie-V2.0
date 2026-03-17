using UnityEngine;

public class RotorHelicopter : MonoBehaviour
{
    public GameObject topRotor;
    public GameObject backRotor;
    public float speed;
    public AudioSource rotorSound;
    void Update()
    {
        topRotor.transform.Rotate(0,speed,0);
        backRotor.transform.Rotate(speed,0,0);
        if (!rotorSound.isPlaying)
        {
            rotorSound.Play();
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            FindObjectOfType<GameManager>().EndLevel();
        }
        
    }
}
