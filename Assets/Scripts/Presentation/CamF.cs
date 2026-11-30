using UnityEngine;

public class CamF : MonoBehaviour
{
    public Transform target;
    public float offsetX = 2.5f;
    public float smoothTime = 0.1f;

    private Vector3 velocidad;

    private void LateUpdate()
    {
        if (target == null) return;

        // Solo sigue al jugador en horizontal
        Vector3 destino = new Vector3(target.position.x + offsetX, transform.position.y, transform.position.z);
        transform.position = Vector3.SmoothDamp(transform.position, destino, ref velocidad, smoothTime);
    }
}
