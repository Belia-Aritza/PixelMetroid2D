using UnityEngine;

// Pinchos retractiles. Su animacion (esconderse, temblar, salir, volver a esconderse) va en bucle.
// Solo hacen dano en la fase final, cuando estan completamente extendidos; el resto del tiempo son inofensivos.
// Cada vez que salen quitan una sola vida al jugador, aunque siga encima mientras estan fuera.
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public class Pinchos : MonoBehaviour
{
    // ============================================================
    // PARTE DE FASE DE LA ANIMACION
    // Averigua si los pinchos estan en la fase peligrosa (extendidos del todo).
    // Se mira el dibujo que muestra la animacion: mientras se ve el pincho largo, estan extendidos.
    // Asi el dano coincide siempre con la animacion, aunque se cambien sus tiempos.
    // (Con la animacion actual, el pincho largo dura del fotograma 184 al 278.)
    // ============================================================
    [Header("Fase peligrosa")]
    // Dibujo de los pinchos completamente extendidos (pinchos_largo)
    [SerializeField] private Sprite spriteExtendido;

    private SpriteRenderer renderizador;
    private bool extendidos;   // true mientras los pinchos estan en la fase peligrosa

    private void ActualizarFase()
    {
        extendidos = renderizador.sprite == spriteExtendido;

        // Al esconderse otra vez, la siguiente salida podra volver a hacer dano
        if (!extendidos)
        {
            yaHizoDano = false;
        }
    }

    // ============================================================
    // PARTE DE ACCION
    // Si el jugador toca los pinchos mientras estan extendidos, pierde una vida.
    // El collider es un trigger que cubre la zona de los pinchos; fuera de la fase peligrosa no se hace nada.
    // ============================================================
    private bool yaHizoDano;   // una sola vida por cada vez que salen los pinchos

    // Stay y no Enter: si el jugador esta dentro cuando salen los pinchos, tambien le tienen que dar
    private void OnTriggerStay2D(Collider2D otro)
    {
        if (!extendidos || yaHizoDano || !otro.CompareTag("Player"))
        {
            return;
        }

        if (otro.TryGetComponent(out MovimientoJugador jugador))
        {
            yaHizoDano = true;
            jugador.QuitarVida();
        }
        else
        {
            Debug.LogError("El objeto Player necesita MovimientoJugador en la raiz");
        }
    }

    // ============================================================
    // CICLO DE VIDA DE UNITY (une las partes)
    // ============================================================
    private void Awake()
    {
        renderizador = GetComponent<SpriteRenderer>();
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    private void Update()
    {
        ActualizarFase();
    }
}
