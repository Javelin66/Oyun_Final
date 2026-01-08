using UnityEngine;
using UnityEngine.SceneManagement; // Sahneyi yeniden yüklemek için bu þart
using UnityEngine.SceneManagement;


public class PlayerMagnet : MonoBehaviour
{

    [Header("Ses Ayarlari")]
    public AudioSource audioSource; // Hoparlörümüz
    public AudioClip ziplamaSesi;   // Zýplama dosyasý
    public AudioClip miknatisSesi;  // Mýknatýs dosyasý
    public AudioClip yanmaSesi;     // Ölme dosyasý

    [Header("Hareket Ayarlari")]
    public float speed = 8f;
    public float jumpForce = 12f;
    private Rigidbody2D rb;
    private bool isGrounded;

    [Header("Miknatis Ayarlari")]
    public int playerPolarity = 1; // 1: Kirmizi, -1: Mavi
    public float magnetForce = 20f;
    public float magnetRange = 10f;
    public LayerMask magneticLayer;

    private SpriteRenderer sr;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        UpdateVisuals();
            // Eðer Inspector'dan sürüklemediysek, kod kendi üzerindeki AudioSource'u otomatik bulur
            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();
            
        }
    }

    void Update()
    {
        // 1. Hareket
        float moveInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
        if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
        {
            if (miknatisSesi != null)
            {
                audioSource.clip = miknatisSesi;
                audioSource.loop = true; // Basýlý tuttukça tekrar etsin
                audioSource.Play();
            }
        }

        // Fare býrakýldýðý an sesi durdur
        if (Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1))
        {
            audioSource.Stop();
        }

        // 2. Ziplayis
        if (isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            audioSource.PlayOneShot(ziplamaSesi);
        }

        // 3. Kutup Degistirme (Sag Tik)
        if (Input.GetMouseButtonDown(1))
        {
            playerPolarity *= -1;
            UpdateVisuals();
        }

        // 4. Miknatis Uygulama (Sol Tik Basili Tutunca)
        if (Input.GetMouseButton(0))
        {
            ApplyMagneticField();
            audioSource.clip = miknatisSesi;
            audioSource.loop = true; // Sesin kesilmemesi için döngüye al
            audioSource.Play();
            audioSource.Stop();
        }

        
        {
            // ... mevcut hareket ve mýknatýs kodlarýn burada kalsýn ...

            // R tuþuna basýldýðýnda mevcut sahneyi baþtan yükle
            if (Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }

    void UpdateVisuals()
    {
        // Karakterin kendisini boyar
        sr.color = (playerPolarity == 1) ? Color.red : Color.blue;
    }

    void ApplyMagneticField()
    {
        Collider2D[] objectsInRange = Physics2D.OverlapCircleAll(transform.position, magnetRange, magneticLayer);

        foreach (Collider2D col in objectsInRange)
        {
            Rigidbody2D targetRb = col.GetComponent<Rigidbody2D>();
            MagneticObject magObj = col.GetComponent<MagneticObject>();

            if (targetRb != null && magObj != null)
            {
                // Zit kutuplar ceker, ayni kutuplar iter
                float forceDir = (playerPolarity * magObj.polarity == -1) ? 1 : -1;
                Vector2 direction = ((Vector2)transform.position - (Vector2)col.transform.position).normalized;

                targetRb.AddForce(direction * forceDir * magnetForce);
            }
        }
    }

    // PlayerMagnet.cs içindeki bu iki metodu bul ve þununla deðiþtir:

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Eðer deðdiðimiz þey "Ground" VEYA "Box" ise zýplayabiliriz
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Box"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Box"))
        {
            isGrounded = false;
        }
    }


    // Kodun en üstünde bu satýr mutlaka olmalý!

private void OnTriggerEnter2D(Collider2D other)
    {
    // Eðer çarptýðýmýz objenin etiketi "Spikes" ise
    if (other.CompareTag("Spikes"))
        {
            Debug.Log("Dikenlere bastýn! Bölüm yeniden yükleniyor...");
                
            // Þu anki sahneyi (Level 2) en baþtan yükle
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            audioSource.PlayOneShot(yanmaSesi);
        }
    }



}