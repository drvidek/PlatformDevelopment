using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ScoreKeeper : MonoBehaviour, IStop, IRestart
{
    // This is a property - a special type of value which controls how to get and set data
    // This property allows anyone to read the value of score (get)
    // It only allows this script to change the value of score (private set)
    public int score { get; private set; }

    [SerializeField] private string highscoreKey;

    public UnityEvent<int> onScoreChange;
    public UnityEvent<int> onScoreFinal;

    public void IncreaseScore(int points)
    {
        score += points;
        onScoreChange.Invoke(score);
    }

    public void Stop()
    {
        onScoreFinal.Invoke(TryToSaveHighScore() ? score : GetHighscore());
    }

    public void Restart()
    {
        score = 0;
    }

    public bool TryToSaveHighScore()
    {
        if (!PlayerPrefs.HasKey(highscoreKey))
        {
            PlayerPrefs.SetInt(highscoreKey, score);
            PlayerPrefs.Save();
            return true;
        }
        if (score > PlayerPrefs.GetInt(highscoreKey))
        {
            PlayerPrefs.SetInt(highscoreKey, score);
            PlayerPrefs.Save();
            return true;
        }
        return false;
    }

    public int GetHighscore()
    {
        return PlayerPrefs.GetInt(highscoreKey);
    }
}
