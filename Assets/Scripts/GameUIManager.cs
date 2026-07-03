using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // NAYA: Scenes load aur restart karne ke liye zaroori hai
using System.Collections;

public class GameUIManager : MonoBehaviour
{
    // Yeh "Singleton" hai, iska matlab isay game mein kahin se bhi call kiya ja sakta hai
    public static GameUIManager Instance;

    [Header("UI References (Purani Settings)")]
    public Text alertText; 

    [Header("Game Over UI Settings (NAYA)")]
    public GameObject gameplayControlsGroup; // Joystick aur baki gameplay buttons ka group
    public GameObject gameOverPanel;         // Game Over / Loose ka elegant panel

    void Awake()
    {
        // Setup Singleton
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // ==========================================
    // PURANI LOGIC (ALERT SYSTEM) - UNTOUCHED
    // ==========================================
    public void ShowAlert(string message, float duration = 2f)
    {
        StopAllCoroutines(); // Agar pehle se koi message chal raha hai toh usay rok do
        StartCoroutine(AlertRoutine(message, duration));
    }

    private IEnumerator AlertRoutine(string message, float time)
    {
        alertText.text = message;           // Message likho
        alertText.gameObject.SetActive(true); // Text ko screen par show karo
        
        yield return new WaitForSeconds(time); // 2 second tak wait karo
        
        alertText.gameObject.SetActive(false); // Text ko wapas gayab kar do
    }
    [Header("Game Win UI Settings (NAYA)")]
    public GameObject gameWinPanel;         // You Win ka elegant panel
    public bool isTreasureStolen = false;   // Yeh check karega ke khazana chori hua ya nahi

    // ==========================================
    // NAYA LOGIC: YOU WIN TRIGGER
    // ==========================================
    public AudioSource alarmAudio; 

    // ==========================================
    // YOU WIN TRIGGER
    // ==========================================
    public void TriggerGameWin()
    {
        // 1. Gameplay controls hide karo
        if (gameplayControlsGroup != null)
            gameplayControlsGroup.SetActive(false);

        // 2. Win panel show karo
        if (gameWinPanel != null)
            gameWinPanel.SetActive(true);

        // 3. NAYA CODE: Alarm ko fauran band (stop) kar do
        if (alarmAudio != null && alarmAudio.isPlaying)
        {
            alarmAudio.Stop();
        }

        // 4. Game ko backend par freeze kar do
        Time.timeScale = 0f; 
    }

    // ==========================================
    // NAYA LOGIC: GAME OVER & BUTTON FUNCTIONS
    // ==========================================
    
    // Is function ko GuardAI call karega jab player pakda jayega
    public void TriggerGameOver()
    {
        // 1. Gameplay controls (joystick aur buttons group) ko hide karo
        if (gameplayControlsGroup != null)
            gameplayControlsGroup.SetActive(false);

        // 2. Elegant Game Over panel ko screen par active (show) karo
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        // 3. Game ko freeze kar do taake peeche guards ya player move na karein
        Time.timeScale = 0f; 
    }

    // Elegant Restart Button ke liye function
    public void RestartGame()
    {
        Time.timeScale = 1f; // Game ki speed wapas normal (freeze se unfreeze) karein
        // Jo scene chal raha hai usay scratch se reload karo
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Elegant Main Menu Button ke liye function
    public void LoadMainMenu()
    {
        Time.timeScale = 1f; // Game ki speed unfreeze karein
        SceneManager.LoadScene("MainMenu"); // Jo aapke main menu wale scene ka naam hai
    }
}