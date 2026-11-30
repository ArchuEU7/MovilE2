using UnityEngine;

public class SpawnerObjetos : MonoBehaviour
{
    public Transform player;
    public GameObject[] obstaclePrefabs;
    public float distanciaDelante = 15f;  // a cuanta distancia del jugador aparecen
    public float separacionMin = 5f;
    public float separacionMax = 10f;
    public float alturaY = -4f;

    private float siguienteX;

    private void Start()
    {
        siguienteX = player.position.x + distanciaDelante;
    }

    private void Update()
    {
        if (player == null) return;

        while (siguienteX < player.position.x + distanciaDelante)
        {
            GameObject prefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];
            Instantiate(prefab, new Vector3(siguienteX, alturaY, 0f), Quaternion.identity);
            siguienteX += Random.Range(separacionMin, separacionMax);
        }
    }
}
