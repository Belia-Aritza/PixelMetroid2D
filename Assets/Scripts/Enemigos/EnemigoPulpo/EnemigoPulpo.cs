using UnityEngine;

// Pulpo volador. Flota quieto hasta que el jugador entra en su zona (un collider trigger de la escena);
// mientras el jugador siga dentro de la zona, lo persigue y, si lo toca, le quita una vida como los cangrejos.
[RequireComponent(typeof(Rigidbody2D))]
public class EnemigoPulpo : MonoBehaviour
{
    // ============================================================
    // PARTE DE ANIMACION Y ORIENTACION
    // Reproduce la animacion de flotar y gira el sprite hacia donde mira.
    // ============================================================
    [Header("Orientacion")]
    // Hacia donde mira el pulpo. Empieza mirando a la derecha.
    [SerializeField] private bool miraHaciaLaDerecha = true;
    // El dibujo original del pulpo mira a la IZQUIERDA, por eso para mirar a la derecha hay que voltearlo (flipX).
    [SerializeField] private bool spriteOriginalMiraALaIzquierda = true;

    [Header("Animacion")]
    [SerializeField] private string nombreAnimacion = "AnimacionFlotarPulpo";

    private SpriteRenderer renderizador;
    private Animator animador;

    private void AnimarPulpo()
    {
        if (animador == null)
        {
            return;
        }

        animador.Play(nombreAnimacion); // el pulpo solo flota, siempre reproduce la misma animacion
    }

    // Cambia hacia donde mira
    public void MirarHacia(bool derecha)
    {
        miraHaciaLaDerecha = derecha;
        OrientarSprite();
    }

    private void OrientarSprite()
    {
        if (renderizador == null) return;

        // Si el dibujo mira a la izquierda, voltearlo equivale a mirar a la derecha (y al reves)
        renderizador.flipX = spriteOriginalMiraALaIzquierda ? miraHaciaLaDerecha : !miraHaciaLaDerecha;
    }

    // ============================================================
    // PARTE DE MOVIMIENTO
    // Detecta si el jugador esta en la zona y, si es asi, se acerca a el.
    // ============================================================
    [Header("Movimiento")]
    // Zona de persecucion: un objeto de la escena con un BoxCollider2D marcado como "Is Trigger".
    // No es hijo del pulpo para que la zona no se mueva con el.
    [SerializeField] private Collider2D zonaPersecucion;
    [SerializeField] private float velocidad = 2.5f;
    // Velocidad al volver a su sitio inicial cuando el jugador sale de la zona
    [SerializeField] private float velocidadVuelta = 2f;
    // Si esta mas cerca que esto del jugador deja de acercarse, para no temblar encima de el
    [SerializeField] private float distanciaMinima = 0.05f;

    private Rigidbody2D fisica;
    private Collider2D colliderJugador;   // el jugador se busca una vez
    private bool persiguiendo;
    private Vector2 posicionInicial;      // se guarda al empezar la partida

    // true si el collider del jugador toca la zona de persecucion
    private bool JugadorEnZona()
    {
        if (zonaPersecucion == null || colliderJugador == null)
        {
            return false;
        }

        return zonaPersecucion.bounds.Intersects(colliderJugador.bounds);
    }

    private void Perseguir()
    {
        Vector2 objetivo = colliderJugador.bounds.center;   // el centro del cuerpo del jugador
        Vector2 posicion = fisica.position;

        if (Vector2.Distance(posicion, objetivo) <= distanciaMinima)
        {
            return;
        }

        fisica.MovePosition(Vector2.MoveTowards(posicion, objetivo, velocidad * Time.fixedDeltaTime));

        // Mira hacia el jugador (con un pequeño margen para que no gire sin parar al estar encima)
        if (Mathf.Abs(objetivo.x - posicion.x) > 0.05f)
        {
            MirarHacia(objetivo.x > posicion.x);
        }
    }

    // Vuelve a la posicion donde empezo la partida
    private void VolverAlInicio()
    {
        Vector2 posicion = fisica.position;

        if (Vector2.Distance(posicion, posicionInicial) <= distanciaMinima)
        {
            return;
        }

        fisica.MovePosition(Vector2.MoveTowards(posicion, posicionInicial, velocidadVuelta * Time.fixedDeltaTime));

        if (Mathf.Abs(posicionInicial.x - posicion.x) > 0.05f)
        {
            MirarHacia(posicionInicial.x > posicion.x);
        }
    }

    // ============================================================
    // PARTE DE ACCION
    // Que pasa cuando el pulpo toca al jugador: le quita una vida, igual que los cangrejos.
    // (El propio jugador se vuelve invulnerable un momento despues de cada golpe.)
    // ============================================================
    private void OnCollisionEnter2D(Collision2D choque)
    {
        QuitarVidaSiEsJugador(choque);
    }

    // Mientras sigan tocandose, el jugador recibe otro golpe en cuanto vuelve a ser vulnerable
    private void OnCollisionStay2D(Collision2D choque)
    {
        QuitarVidaSiEsJugador(choque);
    }

    private void QuitarVidaSiEsJugador(Collision2D choque)
    {
        if (!choque.gameObject.CompareTag("Player")) return;

        if (choque.gameObject.TryGetComponent(out MovimientoJugador jugador))
        {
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
    void Awake()
    {
        renderizador = GetComponent<SpriteRenderer>();
        animador = GetComponent<Animator>();
        fisica = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        OrientarSprite();
        posicionInicial = fisica.position;   // graba donde esta al empezar la partida

        MovimientoJugador jugador = FindFirstObjectByType<MovimientoJugador>();
        if (jugador != null)
        {
            colliderJugador = jugador.GetComponent<Collider2D>();
        }

        if (zonaPersecucion == null)
        {
            Debug.LogWarning("Asigna la zona de persecucion al pulpo", this);
        }
    }

    void Update()
    {
        AnimarPulpo();
        persiguiendo = JugadorEnZona();
    }

    void FixedUpdate()
    {
        if (persiguiendo)
        {
            Perseguir();
        }
        else
        {
            VolverAlInicio();
        }
    }

    // Permite ver el cambio de orientacion al marcar la casilla en el Inspector
    private void OnValidate()
    {
        if (renderizador == null) renderizador = GetComponent<SpriteRenderer>();
        OrientarSprite();
    }
}
