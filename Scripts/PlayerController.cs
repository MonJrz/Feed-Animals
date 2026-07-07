using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private float speed = 20.0f;
    private float turnSpeed = 100.0f;
    private float horizontalInput, verticalInput;
    public Transform projectileSpawnPoint;
    PlayerInput inputs;
    private Rigidbody rb;
    // Start is calledonce before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inputs = GetComponent<PlayerInput>();
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        horizontalInput = inputs.actions["Move"].ReadValue<Vector2>().x;
        verticalInput = inputs.actions["Move"].ReadValue<Vector2>().y;
        // Move player forward and backward
        transform.Translate(Vector3.forward * Time.deltaTime * speed * verticalInput);
        // Turn player left and right
        transform.Rotate(Vector3.up * Time.deltaTime * turnSpeed * horizontalInput);

        /* Versión anterior de input
        verticalInput = Input.GetAxis("Vertical");
        horizontalInput = Input.GetAxis("Horizontal");
     // Move vehicle forward and backward
        transform.Translate(Vector3.forward * Time.deltaTime * speedx * verticalInput);
     // Turn vehicle left and right
        transform.Rotate(Vector3.up * Time.deltaTime * turnSpeed * horizontalInput);     
        */
    }
}
