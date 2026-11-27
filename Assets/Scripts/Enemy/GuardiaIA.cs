using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class GuardiaIA : MonoBehaviour
{
    [Header("Patrulla y Velocidad")]
    public Transform[] puntosPatrulla; // Aqui van los puntos vacios del mapa
    public float velocidadPatrulla = 2.0f;
    public float velocidadPersecucion = 3.2f;

    [Header("Detección")]
    public float rangoVision = 9f;
    public float anguloVision = 60f;
    public LayerMask capaObstaculos; // Marcar solo el layer de las murallas si no se va todo a chuchuncolandia

    private NavMeshAgent agente;
    private Transform jugador;
    private int indiceActual = 0;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        jugador = GameObject.FindGameObjectWithTag("Player").transform;

        if (puntosPatrulla.Length > 0)
            agente.SetDestination(puntosPatrulla[0].position);
    }

    void Update()
    {
        if (PuedeVerJugador())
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
        if (puntosPatrulla.Length == 0) return;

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

    // Dibuja el rango y el cono en la escena para ajustarlo con la luz de la linterna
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
