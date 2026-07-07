using UnityEngine;

public class DetectCollisions : MonoBehaviour
{
    GameManager gameManager;

    private void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();
    }
    void OnTriggerEnter(Collider other)
    {if(other.CompareTag("Player"))
        {
            Destroy(gameObject);
            gameManager.AddLives(-1);
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Animal"))
        {
            gameManager.AddScore(5);
            Destroy(other.gameObject);
            Destroy(other.gameObject);
        }

    }
}
