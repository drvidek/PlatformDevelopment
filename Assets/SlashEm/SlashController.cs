using System.Collections.Generic;
using UnityEngine;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class SlashController : MonoBehaviour
{
    public Slash prefab;

    private List<Slash> slashesActive = new();

    public static Camera mainCamera { get; private set; }

    void Awake()
    {
        mainCamera = Camera.main;
    }

    void FixedUpdate()
    {
        foreach (var slash in slashesActive)
        {
            slash.TryCast();
        }
    }

    public void ReadPointer(Touch touch)
    {
        foreach (var slash in slashesActive)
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
        slash.Initialise(touch);
        slash.onDestroy += () => slashesActive.Remove(slash);
        slashesActive.Add(slash);
    }
}
