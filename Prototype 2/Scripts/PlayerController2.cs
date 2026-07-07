using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerController2 : MonoBehaviour
{
    private float horizontalInputx, verticalInputz;
    public float speed = 10.0f;
    private float xLimit = 15.0f;
    float zLimit = 15f;
    float bottomLimit = 0f;
    public GameObject projectilePrefab;
    public Transform projectileSpawnPoint;
    PlayerInput input;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        input = GetComponent<PlayerInput>();
    }

    // Update is called once per frame
    void Update()
    {
        //Mantiene al jugador en los límites

        if (transform.position.x < -xLimit)
        {
            transform.position = new Vector3(-xLimit, transform.position.y, transform.position.z);
        }
        if (transform.position.x > xLimit)
        {
            transform.position = new Vector3(xLimit, transform.position.y, transform.position.z);
        }
        if (transform.position.z < bottomLimit)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, bottomLimit);
        }
        if(transform.position.z > zLimit)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, zLimit);
        }

        horizontalInputx = input.actions["Move"].ReadValue<Vector2>().x;
        verticalInputz = input.actions["Move"].ReadValue<Vector2>().y;
        transform.Translate(horizontalInputx * Time.deltaTime * speed * Vector3.right);
        transform.Translate(verticalInputz * Time.deltaTime * speed * Vector3.forward);

        //Disparar
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            //Dispara un proyectil
            Instantiate(projectilePrefab, projectileSpawnPoint.position, projectilePrefab.transform.rotation);
        }


     
    }
}
