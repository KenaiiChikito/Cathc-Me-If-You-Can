using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float velocidad = 6f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        // Movimiento con WASD o flechas
        float movX = Input.GetAxisRaw("Horizontal");
        float movZ = Input.GetAxisRaw("Vertical");

        // Se normaliza para que en diagonal no camine mas rapido
        Vector3 direccion = new Vector3(movX, 0f, movZ).normalized;
        rb.linearVelocity = new Vector3(direccion.x * velocidad, rb.linearVelocity.y, direccion.z * velocidad);
    }
}
