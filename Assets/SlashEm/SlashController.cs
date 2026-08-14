using System.Collections.Generic;
using UnityEngine;
using Pointer = Multi.PointerController.Pointer;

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
            slash.Cast();
        }
    }

    public void ReadPointer(Pointer pointer)
    {
        foreach (var slash in slashesActive)
        {
            if (pointer.MatchTouchID(slash.touchID))
            {
                slash.UpdateFromPointer(pointer);
                return;
            }
        }

        AddNewSlash(pointer);
    }

    private void AddNewSlash(Pointer pointer)
    {
        var slash = Instantiate(prefab);
        slash.Initialise(pointer);
        slash.onDestroy += () => slashesActive.Remove(slash);
        slashesActive.Add(slash);
    }
}
