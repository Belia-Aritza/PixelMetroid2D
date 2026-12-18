using System.Collections;
using UnityEngine;

// Puerta de fin de nivel. Empieza cerrada. Cuando el jugador mueve la palanca, espera unos segundos,
// hace la animacion de apertura y se queda abierta para siempre.
// Cuando esta abierta, si el jugador toca su zona de salida se acaba el nivel.
[RequireComponent(typeof(BoxCollider2D))]
public class PuertaFinNivel : MonoBehaviour
{
    // ============================================================
    // PARTE DE ACCION
    // Escucha a la palanca y, tras una espera, ordena abrir la puerta.
    // ============================================================
    [Header("Accion")]
    // Palanca que abre esta puerta
    [SerializeField] private Palanca palanca;
    // Segundos que tarda la puerta en reaccionar despues de mover la palanca
    [SerializeField] private float retardoApertura = 3f;

    private bool abriendose;   // evita abrirla dos veces

    private void AlActivarsePalanca()
    {
        if (abriendose)
        {
            return;
        }

        abriendose = true;
        StartCoroutine(AbrirTrasRetardo());
    }

    private IEnumerator AbrirTrasRetardo()
    {
        yield return new WaitForSeconds(retardoApertura);
        yield return AnimarApertura();
    }

    // ============================================================
    // PARTE DE ANIMACION
    // Cambia los fotogramas de cerrada a completamente abierta, una sola vez.
    // ============================================================
    [Header("Animacion")]
    // De cerrada (0) a completamente abierta (ultimo)
    [SerializeField] private Sprite[] fotogramas;
    [SerializeField] private float segundosPorFotograma = 0.12f;

    private SpriteRenderer renderizador;

    private IEnumerator AnimarApertura()
    {
        if (fotogramas == null || fotogramas.Length == 0)
        {
            yield break;
        }

        // El primero es la puerta cerrada: se salta y se pasa por los demas hasta el ultimo (abierta)
        for (int i = 1; i < fotogramas.Length; i++)
        {
            renderizador.sprite = fotogramas[i];
            yield return new WaitForSeconds(segundosPorFotograma);
        }
        // Se queda en el ultimo fotograma: abierta

        // Solo ahora, con la puerta del todo abierta, se activa la zona de salida
        abierta = true;
        zonaSalida.enabled = true;
    }

    // ============================================================
    // PARTE DE FINAL DE NIVEL
    // La zona de salida es un collider trigger que ocupa la mitad del ancho y la mitad del alto de la puerta
    // (centrado, para dejar bordes a los lados). Si el jugador lo toca con la puerta abierta, acaba el nivel.
    // Mientras la puerta no esta abierta, el collider esta apagado.
    // ============================================================
    private BoxCollider2D zonaSalida;
    private bool abierta;
    private bool nivelAcabado;

    private void OnTriggerEnter2D(Collider2D otro)
    {
        ComprobarSalida(otro);
    }

    // Por si el jugador ya estaba dentro de la zona cuando esta se activa
    private void OnTriggerStay2D(Collider2D otro)
    {
        ComprobarSalida(otro);
    }

    private void ComprobarSalida(Collider2D otro)
    {
        if (!abierta || nivelAcabado || !otro.CompareTag("Player"))
        {
            return;
        }

        if (otro.TryGetComponent(out MovimientoJugador jugador))
        {
            nivelAcabado = true;
            jugador.Victoria();   // guarda el resultado y carga la escena FinNivel
        }
    }

    // ============================================================
    // CICLO DE VIDA DE UNITY (une las partes)
    // ============================================================
    private void Awake()
    {
        renderizador = GetComponent<SpriteRenderer>();
        zonaSalida = GetComponent<BoxCollider2D>();
        zonaSalida.isTrigger = true;
        zonaSalida.enabled = false;   // apagada hasta que la puerta este abierta
    }

    private void OnEnable()
    {
        if (palanca != null)
        {
            palanca.alActivarse += AlActivarsePalanca;
        }
    }

    private void Start()
    {
        if (palanca == null)
        {
            Debug.LogWarning("PuertaFinNivel: asigna la palanca que abre la puerta", this);
        }
        else
        {
            // Por si el OnEnable se ejecuto antes de que existiera la palanca
            palanca.alActivarse -= AlActivarsePalanca;
            palanca.alActivarse += AlActivarsePalanca;
        }
    }

    private void OnDisable()
    {
        if (palanca != null)
        {
            palanca.alActivarse -= AlActivarsePalanca;
        }
    }
}
