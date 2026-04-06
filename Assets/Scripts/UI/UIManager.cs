using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

// RE Siase Student Number: 222052986
// Game Mechanic: Manages all UI (apples, lives, win & game over screens)
public class UIManager : MonoBehaviour
{
    [Header("HUD")]
    public TMP_Text applesText;
    public TMP_Text livesText;

    [Header("Game Over")]
    public GameObject gameOverPanel;

    public GameObject winPanel;        // assign in Inspector

    private void Start()
    {
        // subscribe to GameManager events
        GameManager.Instance.OnAppleChanged += UpdateApples;
        GameManager.Instance.OnLivesChanged += UpdateLives;
        GameManager.Instance.OnWin += ShowWin;
    }

    private void OnDisable()
    {
        // unsubscribe to prevent memory leaks
        GameManager.Instance.OnAppleChanged -= UpdateApples;
        GameManager.Instance.OnLivesChanged -= UpdateLives;
        GameManager.Instance.OnWin -= ShowWin;
    }

    private void OnDestroy()
    {
        // extra safety unsubscribe
        GameManager.Instance.OnAppleChanged -= UpdateApples;
        GameManager.Instance.OnLivesChanged -= UpdateLives;
        GameManager.Instance.OnWin -= ShowWin;
    }

    private void UpdateApples(int amount)
    {
        applesText.text = "Apples: " + amount;           // update apple display
        StartCoroutine(PunchScale(applesText.transform)); // punch animation
    }

    private void UpdateLives(int amount)
    {
        livesText.text = "Lives: " + amount;           // update lives display

        if (amount <= 0)                               // game over
        {
            gameOverPanel.SetActive(true);
            Time.timeScale = 0f;                       // pause game
        }
    }

    private void ShowWin()
    {
        winPanel.SetActive(true);                      // show win screen
        Time.timeScale = 0f;                           // pause game
    }

    private IEnumerator PunchScale(Transform target)
    {
        target.localScale = Vector3.one * 1.3f;        // scale up
        yield return new WaitForSeconds(0.1f);
        target.localScale = Vector3.one;               // scale back
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;                           // unpause
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // reload scene
    }
}