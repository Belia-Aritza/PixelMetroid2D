using UnityEngine;

// Plataforma que se puede atravesar por abajo y por los lados, pero en la que se puede aterrizar por arriba.
// Va en el objeto del tilemap de esa plataforma, junto a su TilemapCollider2D.
//
// QUE ES UN PLATFORM EFFECTOR 2D
// Un "efecto" (Effector) es un componente de Unity que cambia como se comportan las colisiones de un collider.
// El PlatformEffector2D esta pensado para plataformas "de una sola direccion", las tipicas de los juegos de plataformas
// que puedes atravesar saltando desde abajo y luego pisar encima. Con la opcion "Use One Way" activada:
//  - el jugador que viene desde abajo (o desde los lados) pasa a traves de la plataforma;
//  - el jugador que cae desde arriba choca con ella y se queda de pie encima.
// Lo calcula el motor de fisicas solo, asi que no hacen falta temporizadores ni colliders extra,
// y tampoco hay riesgo de que el jugador se quede atascado dentro al atravesarla.
//
// PARA QUE FUNCIONE el collider de la plataforma tiene que tener marcado "Used By Effector".
// El "Surface Arc" es el angulo (centrado hacia arriba) desde el que la plataforma si es solida:
// 180 grados = solo la mitad de arriba, el resto es atravesable.
[RequireComponent(typeof(PlatformEffector2D))]
public class PlataformaUnidireccional : MonoBehaviour
{
    // Angulo de la superficie solida, centrado hacia arriba. 180 = solo la cara de arriba
    [SerializeField, Range(0f, 360f)] private float arcoSuperficie = 180f;

    private void Awake()
    {
        Configurar();
    }

    // Tambien se aplica en el editor al cambiar el valor, para ver el resultado sin darle a Play
    private void OnValidate()
    {
        Configurar();
    }

    private void Configurar()
    {
        PlatformEffector2D efector = GetComponent<PlatformEffector2D>();
        efector.useOneWay = true;              // una sola direccion: solida solo por arriba
        efector.surfaceArc = arcoSuperficie;   // angulo de la cara solida
        efector.useSideFriction = false;       // sin rozamiento en los laterales: el jugador no se agarra a los lados
        efector.useSideBounce = false;         // sin rebote en los laterales
        efector.rotationalOffset = 0f;         // la cara solida mira hacia arriba

        // El collider debe estar marcado como "Usado por el efector" para que este le afecte
        Collider2D colision = GetComponent<Collider2D>();
        if (colision != null)
        {
            colision.usedByEffector = true;
        }
    }
}
