using UnityEngine;

public class Obstaculos : MonoBehaviour
{
    public float distanciaDestruir = 10f; // se borra cuando se queda atras

    private Transform player;

    private void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    private void Update()
    {
        if (player != null && transform.position.x < player.position.x - distanciaDestruir)
            Destroy(gameObject);
    }

    private void OnCollisionEnter2D(Collision2D col) => HitPlayer(col.gameObject);
    private void OnTriggerEnter2D(Collider2D other) => HitPlayer(other.gameObject);

    private void HitPlayer(GameObject go)
    {
        if (go.CompareTag("Player") && GameManager.Instance != null)
            GameManager.Instance.JugadorGolpeado();
    }
}
