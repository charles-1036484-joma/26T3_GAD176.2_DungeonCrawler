using KarmaSystem;
using System.Runtime.CompilerServices;
using UnityEngine;

public class GameStarter : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        GameEvents.TriggerMazeComplete();
        Debug.Log("Maze generation complete. Triggered MazeComplete event.");
    }

    
}
