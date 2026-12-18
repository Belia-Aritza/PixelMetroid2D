using System.Collections;
using UnityEngine;

// Permite matar al cangrejo saltando encima de el, como en Mario.
// Tiene un collider muy fino (un rectangulo) sobre la cabeza. Si el jugador lo toca POR ENCIMA, el cangrejo
// muere de un golpe: parpadea en azul, como el jugador cuando pierde una vida, y desaparece.
// Este script va en el mismo objeto que el collider del cuerpo y el script de movimiento del cangrejo.
[RequireComponent(typeof(BoxCollider2D))]
public class DanoCangrejo : MonoBehaviour
{
    // ============================================================
    // PARTE DE DETECCION
    // Misma logica que el trampolin del orbe (TrampolinOrbe): solo cuenta si el jugador toca la cabeza por arriba.
    // Desde los lados o desde abajo no pasa nada (y entonces el cangrejo le hace dano como siempre).
    // ============================================================
    [Header("Deteccion desde arriba")]
    // Cuanto puede quedar el jugador por debajo de la cara de arriba y seguir contando como "desde arriba".
    // Evita fallos si el jugador cae rapido y entra algo hundido en el collider en un solo fotograma.
    [SerializeField] private float tolerancia = 0.3f;

    private BoxCollider2D cabeza;   // collider fino de arriba (trigger)
    private bool muerto;

    private void OnTriggerEnter2D(Collider2D otro)
    {
        Comprobar(otro);
    }

    private void OnTriggerStay2D(Collider2D otro)
    {
        Comprobar(otro);
    }

    private void Comprobar(Collider2D otro)
    {
        if (muerto || !otro.CompareTag("Player"))
        {
            return;
        }

        // Los pies del jugador deben estar a la altura de la cara de arriba (o por encima).
        // Desde los lados los pies quedan mucho mas bajos.
        float pies = otro.bounds.min.y;
        float caraSuperior = cabeza.bounds.max.y;
        if (pies < caraSuperior - tolerancia)
        {
            return;
        }

        // Ademas el jugador tiene que estar cayendo o parado, no subiendo.
        Rigidbody2D fisica = otro.attachedRigidbody;
        if (fisica != null && fisica.linearVelocity.y > 0.1f)
        {
            return;
        }

        Morir();
    }

    // ============================================================
    // PARTE DE EFECTO
    // Lo que pasa al ser aplastado: se queda quieto y sin hacer dano, parpadea en azul y desaparece.
    // No hay vida que restar: el cangrejo tiene una sola vida.
    // ============================================================
    [Header("Efecto al morir")]
    [SerializeField] private Color colorParpadeo = Color.blue;
    // Tiempo total antes de desaparecer (el jugador es invulnerable 1 segundo tras un golpe)
    [SerializeField, Min(0.01f)] private float segundosParpadeo = 1f;
    // Cada cuanto cambia entre azul y su color normal
    [SerializeField, Min(0.01f)] private float intervaloParpadeo = 0.1f;

    private SpriteRenderer renderizador;

    private void Morir()
    {
        muerto = true;

        // Sin colliders ya no hace dano ni se le puede volver a tocar
        foreach (Collider2D c in GetComponents<Collider2D>())
        {
            c.enabled = false;
        }

        // Se queda quieto: apaga el resto de scripts del cangrejo (su movimiento)
        foreach (MonoBehaviour m in GetComponents<MonoBehaviour>())
        {
            if (m != this)
            {
                m.enabled = false;
            }
        }

        StartCoroutine(ParpadearYDesaparecer());
    }

    private IEnumerator ParpadearYDesaparecer()
    {
        Color colorOriginal = renderizador != null ? renderizador.color : Color.white;
        float transcurrido = 0f;
        bool azul = true;

        while (transcurrido < segundosParpadeo)
        {
            if (renderizador != null)
            {
                renderizador.color = azul ? colorParpadeo : colorOriginal;
            }

            azul = !azul;
            yield return new WaitForSeconds(intervaloParpadeo);
            transcurrido += intervaloParpadeo;
        }

        // Desaparece. Si el cangrejo va dentro de un padre vacio (solo con Transform), se quita tambien
        Transform padre = transform.parent;
        if (padre != null && padre.childCount == 1 && padre.GetComponents<Component>().Length == 1)
        {
            Destroy(padre.gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // ============================================================
    // CICLO DE VIDA DE UNITY (une las partes)
    // ============================================================
    private void Awake()
    {
        cabeza = GetComponent<BoxCollider2D>();
        cabeza.isTrigger = true;   // el jugador no choca con ella, solo la detecta
        renderizador = GetComponent<SpriteRenderer>();
    }
}
