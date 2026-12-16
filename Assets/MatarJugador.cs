using UnityEngine;
using UnityEngine.SceneManagement;

public class MatarJugador : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Reinicia el nivel
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
