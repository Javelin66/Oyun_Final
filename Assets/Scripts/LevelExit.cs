using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Karakterin Tag'inin Player olduðundan emin oluyoruz
        if (other.CompareTag("Player"))
        {
            Debug.Log("Oyuncu kapýya ulaþtý!");

            // Build Settings'deki bir sonraki sahneyi yükle
            int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

            if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(nextSceneIndex);
            }
            else
            {
                Debug.LogError("Hata: Yüklenecek bir sonraki sahne (Level2) Build Settings listesinde bulunamadý!");
            }
        }
        else
        {
            Debug.Log("Kapýya bir þey deðdi ama Tag'i Player deðil: " + other.gameObject.name);
        }
    }
}