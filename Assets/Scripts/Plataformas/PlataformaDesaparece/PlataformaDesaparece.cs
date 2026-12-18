using System.Collections;
using UnityEngine;

// Plataforma intermitente. En bucle: esta visible un rato, parpadea en azul (como el jugador y los cangrejos),
// desaparece y, pasados unos segundos, vuelve a aparecer.
// Mientras esta oculta no tiene collider: si el jugador estaba encima, cae.
// Va en el objeto raiz de la plataforma; los dibujos son hijos y el collider esta en la propia raiz.
[RequireComponent(typeof(BoxCollider2D))]
public class PlataformaDesaparece : MonoBehaviour
{
    // ============================================================
    // PARTE DE RITMO
    // Los tiempos del ciclo. Se pueden cambiar en el Inspector.
    // Ciclo completo = visible + parpadeo + oculta.
    // Para varias plataformas en cadena, dar a cada una un retraso inicial distinto:
    // la primera desaparece antes y las siguientes van detras.
    // ============================================================
    [Header("Ritmo (segundos)")]
    // Espera antes de empezar el ciclo (la plataforma se ve normal mientras tanto)
    [SerializeField, Min(0f)] private float retrasoInicial = 0f;
    // Tiempo que esta visible y solida antes de avisar
    [SerializeField, Min(0.1f)] private float segundosVisible = 3f;
    // Tiempo que parpadea en azul antes de desaparecer (sigue siendo solida)
    [SerializeField, Min(0.1f)] private float segundosParpadeo = 1f;
    // Tiempo que esta oculta, sin collider, antes de volver a aparecer
    [SerializeField, Min(0.1f)] private float segundosOculta = 2f;

    private IEnumerator Ciclo()
    {
        if (retrasoInicial > 0f)
        {
            yield return new WaitForSeconds(retrasoInicial);
        }

        while (true)
        {
            Mostrar(true);
            yield return new WaitForSeconds(segundosVisible);

            yield return Parpadear();

            Mostrar(false);
            yield return new WaitForSeconds(segundosOculta);
        }
    }

    // ============================================================
    // PARTE DE EFECTO VISUAL
    // Parpadeo azul, y mostrar u ocultar todos los dibujos de la plataforma.
    // ============================================================
    [Header("Parpadeo")]
    [SerializeField] private Color colorParpadeo = Color.blue;
    // Cada cuanto cambia entre azul y su color normal
    [SerializeField, Min(0.01f)] private float intervaloParpadeo = 0.1f;

    private SpriteRenderer[] dibujos;
    private Color[] coloresOriginales;

    private IEnumerator Parpadear()
    {
        float transcurrido = 0f;
        bool azul = true;

        while (transcurrido < segundosParpadeo)
        {
            for (int i = 0; i < dibujos.Length; i++)
            {
                dibujos[i].color = azul ? colorParpadeo : coloresOriginales[i];
            }

            azul = !azul;
            yield return new WaitForSeconds(intervaloParpadeo);
            transcurrido += intervaloParpadeo;
        }
    }

    // Muestra u oculta los dibujos Y el collider a la vez (ver parte de colision)
    private void Mostrar(bool mostrar)
    {
        for (int i = 0; i < dibujos.Length; i++)
        {
            dibujos[i].color = coloresOriginales[i];   // quita el azul del parpadeo
            dibujos[i].enabled = mostrar;
        }

        ActivarColision(mostrar);
    }

    // ============================================================
    // PARTE DE COLISION
    // Visible = solida (se puede pisar). Oculta = sin collider (se atraviesa).
    // ============================================================
    private BoxCollider2D colision;

    private void ActivarColision(bool activa)
    {
        colision.enabled = activa;
    }

    // ============================================================
    // CICLO DE VIDA DE UNITY (une las partes)
    // ============================================================
    private void Awake()
    {
        colision = GetComponent<BoxCollider2D>();
        dibujos = GetComponentsInChildren<SpriteRenderer>();
        coloresOriginales = new Color[dibujos.Length];
        for (int i = 0; i < dibujos.Length; i++)
        {
            coloresOriginales[i] = dibujos[i].color;
        }
    }

    private void OnEnable()
    {
        StartCoroutine(Ciclo());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }
}
