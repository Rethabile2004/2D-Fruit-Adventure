using UnityEngine;
using System;

// RE Siase Student Number: 222052986
// Game Mechanic: Manages apples, lives, and game win condition 
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int totalApples;     // set in Inspector to match total apples/apples
    public int apples = 0;
    public int lives = 3;

    // UI listens to these events
    public event Action<int> OnAppleChanged;
    public event Action<int> OnLivesChanged;
    public event System.Action OnWin;
    //public event System.Action<int> OnCoinChanged;
    //public event System.Action<int> OnLivesChanged;
    private void Awake()
    {
        // singleton pattern - only one GameManager
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }
    public void AddLife()
    {
        lives++;
        OnLivesChanged?.Invoke(lives);
    }
    public void AddApple()
    {
        apples++;                          // increase apple count
        OnAppleChanged?.Invoke(apples);     // notify UI

        // check for win
        if (apples >= totalApples)
            OnWin?.Invoke();
    }

    public void LoseLife()
    {
        lives--;                          // reduce lives
        OnLivesChanged?.Invoke(lives);    // notify UI
    }
}