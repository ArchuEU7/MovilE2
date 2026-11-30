using UnityEngine;

public class Movimiento : MonoBehaviour
{
    public float speed = 5f;
    public float fuerzaSalto = 12f;
    public Transform comprobadorSuelo;
    public float radioSuelo = 0.2f;
    public LayerMask capaSuelo;

    private Rigidbody2D rb;
    private bool enSuelo;
    private ITapInput entrada;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Application.targetFrameRate = 60;
    }

    public void Inicializar(ITapInput entrada)
    {
        this.entrada = entrada;
    }

    private void Update()
    {
        enSuelo = Physics2D.OverlapCircle(comprobadorSuelo.position, radioSuelo, capaSuelo);

        if (entrada != null && entrada.HaTocado()) Saltar();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
    }

    private void Saltar()
    {
        if (enSuelo)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
    }

    public void Morir()
    {
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;   // deja de chocar y de caer
        enabled = false;        // Update/FixedUpdate dejan de ejecutarse
    }
}