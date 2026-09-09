using System.Collections.Generic;
using UnityEngine;
using ScreenInteraction = ScreenInteractionController.ScreenInteraction;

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

    public void ReadInteraction(ScreenInteraction screenInteraction)
    {
        foreach (var slash in slashes)
        {
            if (slash.MatchTouch(screenInteraction))
            {
                slash.UpdateFromTouch(screenInteraction);
                return;
            }
        }

        AddNewSlash(screenInteraction);
    }

    private void AddNewSlash(ScreenInteraction screenInteraction)
    {
        var slash = Instantiate(prefab);
        slash.Initialise(screenInteraction, slashData);
        slash.onDestroy += () => slashes.Remove(slash);
        slashes.Add(slash);
    }
}
