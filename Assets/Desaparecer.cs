using UnityEngine;

public class DesaparecerObjeto : MonoBehaviour
{
    public GameObject objetoADesaparecer;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            objetoADesaparecer.SetActive(false);
            Destroy(gameObject); // también desaparece el que tocaste
        }
    }
}