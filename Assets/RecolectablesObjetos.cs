using UnityEngine;

public class RecoleccionSimple : MonoBehaviour
{
    public int objetosRecolectados = 0;
    public float factorPequeno = 0.9f;
    public float factorGrande = 1.1f;

    void Start()
    {
        objetosRecolectados = 0;
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.CompareTag("ObjetoRecolectable") && otro.gameObject.activeSelf)
        {
            string nombre = otro.gameObject.name.ToLower();

            otro.gameObject.SetActive(false);
            objetosRecolectados++;
            Debug.Log("Objetos recolectados: " + objetosRecolectados + " - Tocó: " + nombre);

            // Si se llama "grande" -> GRANDE
            // Si se llama "pequeno" o cualquier otro -> PEQUEÑO
            if (nombre.Contains("grande"))
            {
                HacerMasGrande();
            }
            else
            {
                HacerMasPequeno();
            }
        }
    }

    void HacerMasPequeno()
    {
        transform.localScale *= factorPequeno;
    }

    void HacerMasGrande()
    {
        transform.localScale *= factorGrande;
    }
}