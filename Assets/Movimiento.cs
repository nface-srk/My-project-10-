using UnityEngine;
using UnityEngine.InputSystem;

public class MovimientoJugadorTop : MonoBehaviour
{
    public float velocidad = 4;
    public float fuerzaSalto = 5;
    Rigidbody2D cuerpo;
    bool enSuelo = true;

    void Start()
    {
        cuerpo = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        var teclado = Keyboard.current;
        if (teclado == null) return;

        float moverX = 0;
        if (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed) moverX = -1;
        if (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed) moverX = 1;

        cuerpo.linearVelocity = new Vector2(moverX * velocidad, cuerpo.linearVelocity.y);

        if (teclado.spaceKey.wasPressedThisFrame && enSuelo)
        {
            cuerpo.linearVelocity = new Vector2(cuerpo.linearVelocity.x, fuerzaSalto);
            enSuelo = false;
        }
    }

    // Si choca con ALGO abajo, ya puede saltar otra vez
    void OnCollisionEnter2D(Collision2D collision)
    {
        enSuelo = true;
    }
}