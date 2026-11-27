using UnityEngine;

public class SpawnerObjetos : MonoBehaviour
{
    public Transform player;
    public GameObject[] obstaclePrefabs;
    public float distanciaDelante = 15f;  // a cuánto del jugador aparece
    public float separacionMin = 5f;      // hueco mínimo entre obstáculos
    public float separacionMax = 10f;     // hueco máximo entre obstáculos
    public float alturaY = -4f;           // altura del suelo

    float siguienteX;

    void Start()
    {
        siguienteX = player.position.x + distanciaDelante;
    }

    void Update()
    {
        if (player == null) return; // el jugador ha muerto

        while (siguienteX < player.position.x + distanciaDelante)
        {
            GameObject prefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];
            Instantiate(prefab, new Vector3(siguienteX, alturaY, 0f), Quaternion.identity);
            siguienteX += Random.Range(separacionMin, separacionMax);
        }
    }
}