using UnityEngine;

// Ajusta el panel para que la UI no quede debajo del notch
[RequireComponent(typeof(RectTransform))]
public class SafeArea : MonoBehaviour
{
    private RectTransform rect;
    private Rect ultimaZona;
    private Vector2Int ultimaResolucion;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        Aplicar();
    }

    private void Update()
    {
        // Por si se gira la pantalla
        if (Screen.safeArea != ultimaZona || Screen.width != ultimaResolucion.x || Screen.height != ultimaResolucion.y)
            Aplicar();
    }

    private void Aplicar()
    {
        ultimaZona = Screen.safeArea;
        ultimaResolucion = new Vector2Int(Screen.width, Screen.height);

        Vector2 min = ultimaZona.position;
        Vector2 max = ultimaZona.position + ultimaZona.size;
        min.x /= Screen.width;
        min.y /= Screen.height;
        max.x /= Screen.width;
        max.y /= Screen.height;

        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
