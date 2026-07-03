using UnityEngine;
using UnityEngine.SceneManagement; // Scene load karne ke liye yeh zaroori hai

public class MainMenuController : MonoBehaviour
{
    // Yeh function hum Button ke click par call karenge
    public void PlayGame()
    {
        // "GameplayScene" ki jagah aapke asli game scene ka naam aayega
        SceneManager.LoadScene("Game"); 
    }

    // Agar player game close karna chahe (Mobile/PC par kaam karega)
    public void QuitGame()
    {
        Debug.Log("Game Quit Ho Gaya!"); // Editor mein check karne ke liye
        Application.Quit(); // Asli build mein game close kar dega
    }
}