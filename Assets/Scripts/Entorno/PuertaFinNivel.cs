using System.Collections;
using UnityEngine;

// Puerta de fin de nivel. Empieza cerrada. Cuando el jugador mueve la palanca, espera unos segundos,
// hace la animacion de apertura y se queda abierta para siempre.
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
    }

    // ============================================================
    // CICLO DE VIDA DE UNITY (une las partes)
    // ============================================================
    private void Awake()
    {
        renderizador = GetComponent<SpriteRenderer>();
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
