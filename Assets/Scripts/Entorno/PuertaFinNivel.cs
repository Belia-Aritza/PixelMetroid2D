using UnityEngine;

// Abre la puerta cuando el jugador se acerca y la cierra si se aleja.
// Los fotogramas van de cerrada (0) a completamente abierta (ultimo).
public class PuertaFinNivel : MonoBehaviour
{
    [Header("Fotogramas (de cerrada a abierta)")]
    [SerializeField] private Sprite[] fotogramas;

    [Header("Comportamiento")]
    [SerializeField] private float distanciaApertura = 7f;
    [SerializeField] private float segundosPorFotograma = 0.12f;

    private SpriteRenderer renderizador;
    private Transform jugador;
    private int fotogramaActual;
    private float temporizador;

    private void Awake()
    {
        renderizador = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        MovimientoJugador movimiento = FindFirstObjectByType<MovimientoJugador>();
        if (movimiento != null)
        {
            jugador = movimiento.transform;
        }
        else
        {
            Debug.LogWarning("PuertaFinNivel: no se encontro al jugador en la escena", this);
        }
    }

    private void Update()
    {
        if (jugador == null || fotogramas == null || fotogramas.Length == 0)
        {
            return;
        }

        // Si el jugador esta cerca queremos el ultimo fotograma (abierta), si no el primero (cerrada)
        float distancia = Vector2.Distance(transform.position, jugador.position);
        int objetivo = distancia <= distanciaApertura ? fotogramas.Length - 1 : 0;

        if (fotogramaActual == objetivo)
        {
            temporizador = 0f;
            return;
        }

        // Avanza o retrocede un fotograma cada cierto tiempo para que se vea la animacion
        temporizador += Time.deltaTime;
        if (temporizador >= segundosPorFotograma)
        {
            temporizador = 0f;
            fotogramaActual += fotogramaActual < objetivo ? 1 : -1;
            renderizador.sprite = fotogramas[fotogramaActual];
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, distanciaApertura);
    }
}
