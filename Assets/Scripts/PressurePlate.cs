using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    public GameObject door; // Açýlacak kapýyý buraya sürükleyeceðiz
    public Color activeColor = Color.green;
    private Color originalColor;
    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        originalColor = sr.color;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Kutunun Tag'ini "Box" yapmayý unutma!
        if (other.CompareTag("Box"))
        {
            sr.color = activeColor;
            door.SetActive(false); // Kapýyý gizle (açýlmýþ olur)
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Box"))
        {
            sr.color = originalColor;
            door.SetActive(true); // Kapýyý tekrar göster (kapanmýþ olur)
        }
    }
}