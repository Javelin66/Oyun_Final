using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuControl : MonoBehaviour
{
    public void OyunaBasla()
    {
        SceneManager.LoadScene("Level1");
    }

    public void OyundanCik()
    {
        Debug.Log("Oyundan Cikildi!");
        Application.Quit();
    }
}