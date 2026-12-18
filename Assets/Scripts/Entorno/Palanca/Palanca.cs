using UnityEngine;

// Palanca del mapa.
// Esta oculta (y sin collider) hasta que el jugador recoge todos los orbes. Cuando aparece, el jugador
// puede rozarla y la palanca hace su animacion de un lado al otro.
// Este script va en el objeto padre "Palanca"; el dibujo (hijo) lleva el SpriteRenderer, el Animator y el collider.
public class Palanca : MonoBehaviour
{
    // ============================================================
    // PARTE DE VISIBILIDAD
    // Oculta la palanca al empezar y la muestra al quedar 0 orbes.
    // Mientras esta oculta NO hay collider; cuando se muestra, el collider se activa.
    // ============================================================
    [Header("Visibilidad")]
    // Hijo con el sprite, el Animator y el collider. Es lo que se oculta y se muestra;
    // el script va en el padre para seguir funcionando mientras el dibujo esta oculto.
    [SerializeField] private GameObject dibujo;
    // Etiqueta de los orbes: es el mismo contador que usa el HUD ("Objetos: N")
    [SerializeField] private string etiquetaOrbes = "PowerUp";

    private bool visible;            // true = la palanca se ve y su collider funciona
    private Collider2D zonaContacto; // collider del dibujo (trigger)

    private void ComprobarOrbes()
    {
        if (visible)
        {
            return;
        }

        // Mismo dato que usa MovimientoJugador para el HUD: cuantos orbes quedan en la escena
        int orbesRestantes = GameObject.FindGameObjectsWithTag(etiquetaOrbes).Length;

        if (orbesRestantes == 0)
        {
            MostrarPalanca(true);
        }
    }

    // El estado "visible" manda: oculta = dibujo apagado y collider apagado; visible = los dos encendidos
    private void MostrarPalanca(bool mostrar)
    {
        visible = mostrar;

        if (dibujo != null)
        {
            dibujo.SetActive(mostrar);
        }

        if (zonaContacto != null)
        {
            zonaContacto.enabled = mostrar;
        }
    }

    // ============================================================
    // PARTE DE ANIMACION
    // Lanza la animacion de la palanca: imagen inicial -> intermedia -> final.
    // ============================================================
    [Header("Animacion")]
    [SerializeField] private string parametroActivar = "Activar";   // trigger del Animator

    private Animator animador;

    private void LanzarAnimacion()
    {
        if (animador != null)
        {
            animador.SetTrigger(parametroActivar);
        }
    }

    // ============================================================
    // PARTE DE ACCION
    // Detecta si el jugador roza la palanca (solo cuando es visible) y la activa una vez.
    // ============================================================
    // Aviso para otros objetos (la puerta) de que el jugador ha movido la palanca
    public event System.Action alActivarse;

    private Collider2D colliderJugador;
    private bool activada;

    private void ComprobarContactoJugador()
    {
        // Oculta, ya activada o sin datos: no hace nada
        if (!visible || activada || zonaContacto == null || colliderJugador == null)
        {
            return;
        }

        // El jugador la roza si su collider toca el collider de la palanca
        if (zonaContacto.bounds.Intersects(colliderJugador.bounds))
        {
            activada = true;
            LanzarAnimacion();
            alActivarse?.Invoke();
        }
    }

    // ============================================================
    // CICLO DE VIDA DE UNITY (une las partes)
    // ============================================================
    void Awake()
    {
        if (dibujo != null)
        {
            animador = dibujo.GetComponent<Animator>();
            zonaContacto = dibujo.GetComponent<Collider2D>();
            if (zonaContacto != null)
            {
                zonaContacto.isTrigger = true;
            }
        }
    }

    void Start()
    {
        MostrarPalanca(false);   // oculta y sin collider desde el principio (en el editor se ve para poder colocarla)

        MovimientoJugador jugador = FindFirstObjectByType<MovimientoJugador>();
        if (jugador != null)
        {
            colliderJugador = jugador.GetComponent<Collider2D>();
        }
    }

    void Update()
    {
        ComprobarOrbes();
        ComprobarContactoJugador();
    }
}
