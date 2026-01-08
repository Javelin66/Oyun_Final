using UnityEngine;

public class MagneticObject : MonoBehaviour
{
    public int polarity = 1; // 1: Artý, -1: Eksi
    public SpriteRenderer outlineRenderer; // Buraya alttaki objeyi sürükleyeceðiz

    private Rigidbody2D rb;
    private SpriteRenderer mainRenderer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        mainRenderer = GetComponent<SpriteRenderer>();

        // Ana kutuyu kendi orijinal rengine (Beyaz) sabitle
        if (mainRenderer != null)
        {
            mainRenderer.color = Color.white;
        }

        // Sadece dýþ çerçeveyi renklendir
        if (outlineRenderer != null)
        {
            outlineRenderer.color = (polarity == 1) ? Color.red : Color.blue;
        }
    }

    public void ApplyForce(Vector2 direction, float strength)
    {
        if (rb != null) rb.AddForce(direction * strength);
    }
}