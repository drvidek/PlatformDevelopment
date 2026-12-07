using System.Linq;
using UnityEngine;

public interface IRestart
{
    public void Restart();
}

public interface IStop
{
    public void Stop();
}

public class RoundManager : MonoBehaviour
{
    // Singleton - a design pattern to help simplify accessing objects
    // A singleton is a static instance of a class
    // It should be the ONLY instance of the class in your scene/in memory
    // It acts as a central source of information and functionality
    // It is publicly accessible for other scripts to reference and read
    // It cannot be set by an external script, and we must make sure there is only one instance active
    private static RoundManager _singleton;

    public static RoundManager Singleton
    {
        get
        {
            return _singleton;
        }
        private set
        {
            // If a singleton is already set
            if (_singleton != null)
            {
                // Display a warning
                Debug.LogWarning("RoundManager already has a singleton! Make sure there is only one RoundManager in your scene.");

                // Destroy the imposter component
                Destroy(value);

                // Stop here
                return;
            }

            // Otherwise we can set this component as the singleton
            _singleton = value;
        }
    }

    public bool roundActive { get; private set; }

    private IStop[] stoppers;
    
    private IRestart[] restarters;

    public void Awake()
    {
        Singleton = this;
        stoppers = FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None).OfType<IStop>().ToArray();
        restarters = FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None).OfType<IRestart>().ToArray();
    }

    private void OnDestroy()
    {
        if (Singleton == this)
            _singleton = null;
    }


    public void Start()
    {
        Application.targetFrameRate = 60;
    }

    public void NewGame()
    {
        roundActive = true;

        foreach (IRestart item in restarters)
        {
            item.Restart();
        }
    }

    public void EndGame()
    {
        roundActive = false;
        foreach (IStop item in stoppers)
        {
            item.Stop();
        }
    }
}
