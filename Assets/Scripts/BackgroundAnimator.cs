using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class BackgroundAnimator : MonoBehaviour
{
    [Header("Speed Settings")]
    [Tooltip("Width growth rate per second. Negative values shrink it.")]
    [SerializeField] private float xSpeed = 10f;
    [Tooltip("Height growth rate per second. Negative values shrink it.")]
    [SerializeField] private float ySpeed = 10f;

    [Header("Initial Dimensions")]
    [Tooltip("The initial width and height boundaries.")]
    [SerializeField] private Vector2 initValues = new Vector2(1f, 1f);
    [SerializeField] private Vector2 minValues = new Vector2(50f, 50);
    [SerializeField] private Vector2 maxValues = new Vector2(100f, 100);

    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.size = initValues;
    }

    void Update()
    {
        if (spriteRenderer == null) return;

        Vector2 currentSize = spriteRenderer.size;

        // Apply movement over time
        currentSize.x += xSpeed * Time.deltaTime;
        currentSize.y += ySpeed * Time.deltaTime;

        // --- X Axis Bounds Check ---
        if (xSpeed >= 0)
        {
            // Positive Speed: Reset to init values when it grows too large
            if (currentSize.x >= maxValues.x) currentSize.x = minValues.x;
        }
        else
        {
            // Negative Speed: Warp to 1000 when it drops below the init value
            if (currentSize.x <= minValues.x) currentSize.x = maxValues.x;
        }

        // --- Y Axis Bounds Check ---
        if (ySpeed >= 0)
        {
            // Positive Speed: Reset to init values when it grows too large
            if (currentSize.y >= maxValues.y) currentSize.y = minValues.y;
        }
        else
        {
            // Negative Speed: Warp to 1000 when it drops below the init value
            if (currentSize.y <= minValues.y) currentSize.y = maxValues.y;
        }

        // Apply calculated size back to the renderer
        spriteRenderer.size = currentSize;
    }
}
