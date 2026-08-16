using System.Collections.Generic;
using UnityEngine;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class SlashController : MonoBehaviour
{
    public Slash prefab;

    public Slash.Data slashData;

    private List<Slash> slashes = new();

    public static Camera mainCamera { get; private set; }

    void Awake()
    {
        mainCamera = Camera.main;
    }

    void FixedUpdate()
    {
        foreach (var slash in slashes)
        {
            slash.TryCast();
        }
    }

    public void ReadTouch(Touch touch)
    {
        foreach (var slash in slashes)
        {
            if (slash.MatchTouch(touch))
            {
                slash.UpdateFromTouch(touch);
                return;
            }
        }

        AddNewSlash(touch);
    }

    private void AddNewSlash(Touch touch)
    {
        var slash = Instantiate(prefab);
        slash.Initialise(touch, slashData);
        slash.onDestroy += () => slashes.Remove(slash);
        slashes.Add(slash);
    }
}
