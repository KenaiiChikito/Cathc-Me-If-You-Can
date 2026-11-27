using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class GuardiaIA : MonoBehaviour
{
    [Header("Patrulla y Velocidad")]
    public Transform[] puntosPatrulla; // Aqui van los puntos vacios del mapa
    public float velocidadPatrulla = 2.0f; //Velocidad de movimiento estandar
    public float velocidadPersecucion = 3.2f; //Aumenta cuando comienza a perseguir al enemigo

    [Header("Detección")]
    public float rangoVision = 9f; //este es del Gizmos (la esferita amarilla
    public float anguloVision = 60f; //este es el cono de vision 
    public LayerMask capaObstaculos; // Marcar solo el layer de las murallas si no se va todo a chuchuncolandia

    private NavMeshAgent agente; //Esto me busca el componente NavMeshAgent del enemigo
    private Transform jugador;
    private int indiceActual = 0; 

    void Start()
    {
        agente = GetComponent<NavMeshAgent>(); //Mentira aqui toma el componente de NavMeshAgent xD lo de arriba verifica si existe en el objeto
        jugador = GameObject.FindGameObjectWithTag("Player").transform; //Con esto busca al objeto con tag Player

        if (puntosPatrulla.Length > 0) //Aqui revisa si le quedan puntos donde puede ir
            agente.SetDestination(puntosPatrulla[0].position); //si le quedan puntos donde ir va hacia el siguiente en la lista
    }

    void Update()
    {
        if (PuedeVerJugador()) //si ve al jugador dispara persecucion
        {
            agente.speed = velocidadPersecucion;
            agente.SetDestination(jugador.position);
        }
        else
        {
            // Si me pierde de vista se frena y vuelve a patrullar (sacado de youtube)
            if (agente.speed == velocidadPersecucion)
                agente.ResetPath();

            agente.speed = velocidadPatrulla;
            Patrullar();
        }
    }

    void Patrullar()
    {
        if (puntosPatrulla.Length == 0) return; //Si no hay puntos va al siguiente, aqui revisa si quedan puntos a los que ir en la lista

        // Pasa al siguiente punto en
        // bucle cuando llega al actual
        if (!agente.pathPending && 
            agente.remainingDistance < 0.5f)
        {
            indiceActual = (indiceActual + 1)
                % puntosPatrulla.Length;
            agente.SetDestination(puntosPatrulla
                [indiceActual].position);
        }
    }

    bool PuedeVerJugador() //Me apoye de una IA para este punto porque
                           //tenia problemas con el porque atravezaba
                           //los muros y me fallaba el Raycast
    {
        // Se revisa desde la mitad del Guardian
        // (mas o menos) para que no choque raro con el piso
        Vector3 origenOjos = transform.position + Vector3.up * 0.8f;
        Vector3 objetivoPecho = jugador.position + Vector3.up * 0.8f;

        Vector3 direccionAlJugador = (objetivoPecho - origenOjos).normalized;
        float distancia = Vector3.Distance(origenOjos, objetivoPecho);

        // Revisa distancia, angulo de la linterna y si hay una muralla en medio
        if (distancia <= rangoVision && Vector3.Angle
            (transform.forward, direccionAlJugador) <= anguloVision / 2f)
        {
            // Uso SphereCast en vez de Raycast normal para que no detecte
            // por las esquinas de las paredes (me ayude de una IA para saber el
            // porque no me funcionaba con raycast normal)
            if (!Physics.SphereCast(origenOjos, 0.25f, direccionAlJugador,
                out RaycastHit hit, distancia, capaObstaculos, QueryTriggerInteraction.Ignore))
            {
                return true;
            }
        }
        return false;
    }

    // Dibuja el rango y el cono en la escena para ajustarlo con la luz de la lightpot
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, rangoVision);

        Vector3 lineaIzq = Quaternion.Euler(0, -anguloVision / 2f, 0) * transform.forward * rangoVision;
        Vector3 lineaDer = Quaternion.Euler(0, anguloVision / 2f, 0) * transform.forward * rangoVision;

        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, lineaIzq);
        Gizmos.DrawRay(transform.position, lineaDer);
    }

    // Si me pega, se reinicia el nivel
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
