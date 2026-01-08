using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishGame : MonoBehaviour
{
    // Inspector'dan buraya "MainMenu" yazacaðýz
    public string menuSceneName = "MainMenu";

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Kapýya çarpan oyuncu mu?
        if (other.CompareTag("Player"))
        {
            Debug.Log("Oyun bitti! Ana menüye dönülüyor...");
            SceneManager.LoadScene(menuSceneName);
        }
    }
}