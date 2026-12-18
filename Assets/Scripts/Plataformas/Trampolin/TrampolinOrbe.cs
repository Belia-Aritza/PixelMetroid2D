using UnityEngine;

// Trampolin con forma de orbe.
// Idle: el mini suelo de arriba es SOLIDO. Si el jugador cae encima, lo impulsa hacia arriba
// y arranca la animacion de romperse. Mientras dura la animacion el mini suelo deja de ser solido
// y vuelve a serlo cuando el orbe regresa a Idle.
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(CircleCollider2D))]
public class TrampolinOrbe : MonoBehaviour
{
    // ============================================================
    // PARTE DE ANIMACION
    // Solo se ocupa de lanzar la animacion y de saber en que estado esta.
    // ============================================================
    [Header("Animacion")]
    [SerializeField] private string parametroRomper = "Romper";   // trigger del Animator
    [SerializeField] private string nombreEstadoIdle = "Idle";    // estado de reposo del Animator

    private Animator animador;

    // Lanza la animacion Romper -> Reconstruir -> Idle que esta en el controller
    private void LanzarAnimacion()
    {
        animador.SetTrigger(parametroRomper);
    }

    // true cuando el orbe esta quieto en Idle (no esta rompiendose ni reconstruyendose)
    private bool EstaEnIdle()
    {
        return animador.GetCurrentAnimatorStateInfo(0).IsName(nombreEstadoIdle) && !animador.IsInTransition(0);
    }

    // ============================================================
    // PARTE DE ACCION
    // El mini suelo (collider), el impulso al jugador y cuando es solido o no.
    // ============================================================
    [Header("Accion")]
    // 1 = impulsa exactamente igual que el salto del jugador. Subelo o bajalo para probar.
    [SerializeField] private float multiplicadorImpulso = 1f;
    // Cuanto puede quedar el jugador por debajo de la cara de arriba y seguir contando como "desde arriba"
    [SerializeField] private float tolerancia = 0.3f;

    private BoxCollider2D miniSuelo;
    private CircleCollider2D cuerpo;   // collider circular: la esfera como pared solida
    private bool roto;               // true desde que lo pisan hasta que vuelve a Idle
    private bool haSalidoDeIdle;     // para no confundir el primer fotograma (el Animator aun esta en Idle)

    private void Awake()
    {
        animador = GetComponent<Animator>();
        miniSuelo = GetComponent<BoxCollider2D>();
        miniSuelo.isTrigger = false;   // en reposo es solido
        miniSuelo.enabled = true;
        cuerpo = GetComponent<CircleCollider2D>();
        cuerpo.isTrigger = false;
        cuerpo.enabled = true;
    }

    private void Update()
    {
        if (!roto)
        {
            return;
        }

        // Vigilamos el Animator: cuando sale de Idle sabemos que la animacion ha empezado,
        // y cuando vuelve a Idle despues de eso hacemos solido el mini suelo otra vez.
        if (!EstaEnIdle())
        {
            haSalidoDeIdle = true;
        }
        else if (haSalidoDeIdle)
        {
            roto = false;
            haSalidoDeIdle = false;
            miniSuelo.enabled = true;   // vuelve a ser solido
            cuerpo.enabled = true;      // y la esfera vuelve a ser solida por todos lados
        }
    }

    // Al ser solido, el jugador "choca" con el mini suelo y entra por aqui
    private void OnCollisionEnter2D(Collision2D choque)
    {
        // Solo cuenta el choque con el mini suelo; el collider circular del cuerpo es solo una pared (en reposo)
        if (choque.otherCollider != miniSuelo || roto || !choque.collider.CompareTag("Player"))
        {
            return;
        }

        // Los pies del jugador deben estar a la altura de la cara de arriba (o por encima).
        // Desde los lados o desde abajo los pies quedan mucho mas bajos y no pasa nada.
        float pies = choque.collider.bounds.min.y;
        float caraSuperior = miniSuelo.bounds.max.y;
        if (pies < caraSuperior - tolerancia)
        {
            return;
        }

        if (!choque.collider.TryGetComponent(out MovimientoJugador jugador))
        {
            return;
        }

        ImpulsarJugador(choque.collider.attachedRigidbody, jugador);

        // En cuanto empieza la animacion el mini suelo deja de ser solido
        roto = true;
        haSalidoDeIdle = false;
        miniSuelo.enabled = false;
        cuerpo.enabled = false;     // mientras esta rota se puede atravesar por todos lados
        LanzarAnimacion();
    }

    // Mismas matematicas que el salto del jugador (MovimientoJugador.MoverJugador):
    // fisica.AddForce(Vector2.up * fuerzaImpulso, ForceMode2D.Impulse)
    private void ImpulsarJugador(Rigidbody2D fisica, MovimientoJugador jugador)
    {
        // El salto del jugador parte con velocidad vertical ~0. Si cae encima, la ponemos a 0
        // para que el impulso sea igual que un salto normal y no se reste a la caida.
        fisica.linearVelocity = new Vector2(fisica.linearVelocity.x, 0f);
        fisica.AddForce(Vector2.up * jugador.fuerzaImpulso * multiplicadorImpulso, ForceMode2D.Impulse);
    }
}
