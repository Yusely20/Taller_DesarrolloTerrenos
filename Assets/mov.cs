using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 8f;
    public float rotationSpeed = 180f;
    public float jumpForce = 7f;

    private Rigidbody rb;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // 1. BLOQUEO TOTAL DE ROTACIÓN FÍSICA
        // Esto evita que el suelo o los choques lo hagan girar solo.
        rb.constraints = RigidbodyConstraints.FreezeRotationX |
                         RigidbodyConstraints.FreezeRotationY |
                         RigidbodyConstraints.FreezeRotationZ;

        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
    }

    void Update()
    {
        // Salto: Se queda en Update para detectar el click al instante
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    void FixedUpdate()
    {
        float moveInput = 0f;
        float turnInput = 0f;

        // Entradas de Flechas
        if (Input.GetKey(KeyCode.DownArrow)) moveInput = 1f;
        else if (Input.GetKey(KeyCode.UpArrow)) moveInput = -1f;

        if (Input.GetKey(KeyCode.LeftArrow)) turnInput = -1f;
        else if (Input.GetKey(KeyCode.RightArrow)) turnInput = 1f;

        // 2. ROTACIÓN MANUAL 
        // Usamos transform.Rotate porque el Rigidbody está congelado
        float turn = turnInput * rotationSpeed * Time.fixedDeltaTime;
        transform.Rotate(0, turn, 0);

        // 3. MOVIMIENTO LIMPIO
        Vector3 direction = transform.forward * moveInput * speed;
        rb.linearVelocity = new Vector3(direction.x, rb.linearVelocity.y, direction.z);

        // 4. ANULAR CUALQUIER GIRO FÍSICO RESIDUAL
        rb.angularVelocity = Vector3.zero;
    }

    // Detección de suelo
    void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground")) isGrounded = true;
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground")) isGrounded = false;
    }
}