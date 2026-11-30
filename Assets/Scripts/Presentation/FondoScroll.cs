using UnityEngine;

public class FondoScroll : MonoBehaviour
{
    [Range(0f, 1f)] public float factor = 0.3f; // 0 = quieto, 1 = igual que el suelo

    private Transform cam;
    private float anchoSprite;

    private void Start()
    {
        cam = transform.parent;
        anchoSprite = GetComponent<SpriteRenderer>().sprite.bounds.size.x * transform.localScale.x;
    }

    private void LateUpdate()
    {
        float x = -(cam.position.x * factor) % anchoSprite;
        transform.localPosition = new Vector3(x, transform.localPosition.y, transform.localPosition.z);
    }
}
