using System.Collections;
using UnityEngine;

public class Target : MonoBehaviour
{
    private Rigidbody rb;
    [SerializeField] private GameManager gameManager;
    public int pointValue;
    public GameObject explosionFx;

    public float timeOnScreen = 1.0f;

    private float minValueX = -3.75f;
    private float minValueY = -3.75f;
    private float spaceBetweenSquares = 2.5f;
    
    public void Initialize(GameManager manager)
    {
        gameManager = manager;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        transform.position = RandomSpawnPosition(); 
        StartCoroutine(RemoveObjectRoutine());
    }

    private void OnMouseDown()
    {
        if (gameManager.isGameActive)
        {
            Destroy(gameObject);
            gameManager.UpdateScore(pointValue);
            Explode();
        }
    }

    Vector3 RandomSpawnPosition()
    {
        float spawnPosX = minValueX + (RandomSquareIndex() * spaceBetweenSquares);
        float spawnPosY = minValueY + (RandomSquareIndex() * spaceBetweenSquares);

        Vector3 spawnPosition = new Vector3(spawnPosX, spawnPosY, 0);
        return spawnPosition;
    }

    int RandomSquareIndex ()
    {
        return Random.Range(0, 4);
    }

    private void OnTriggerEnter(Collider other)
    {
        Destroy(gameObject);

        if (other.gameObject.CompareTag("Sensor") && !gameObject.CompareTag("Bad"))
        {
            gameManager.GameOver();
        } 
    }

    void Explode ()
    {
        Instantiate(explosionFx, transform.position, explosionFx.transform.rotation);
    }

    IEnumerator RemoveObjectRoutine ()
    {
        yield return new WaitForSeconds(timeOnScreen);

        if (gameManager.isGameActive)
        {
            transform.Translate(Vector3.forward * 5, Space.World);
        }
    }
}