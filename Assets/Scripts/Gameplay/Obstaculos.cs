using UnityEngine;

public class Obstaculos : MonoBehaviour
{
    public float distanciaDestruir = 10f; // se borra al quedar tan atrás

    Transform player;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (player != null && transform.position.x < player.position.x - distanciaDestruir)
            Destroy(gameObject);
    }

    void OnCollisionEnter2D(Collision2D col) => HitPlayer(col.gameObject);
    void OnTriggerEnter2D(Collider2D other) => HitPlayer(other.gameObject);

    void HitPlayer(GameObject go)
    {
        if (go.CompareTag("Player") && GameManager.Instance != null)
            GameManager.Instance.JugadorGolpeado();
    }
}