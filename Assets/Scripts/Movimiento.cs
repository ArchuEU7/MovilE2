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

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Application.targetFrameRate = 60;
    }

    private void Update()
    {
        enSuelo = Physics2D.OverlapCircle(comprobadorSuelo.position, radioSuelo, capaSuelo);

        if (HaPulsado()) Saltar();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
    }

    private bool HaPulsado()
    {
#if UNITY_EDITOR
        return Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space);
#else
        return Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began;
#endif
    }

    private void Saltar()
    {
        if (enSuelo)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
    }
}