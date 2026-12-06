using System;

namespace KarmaSystem
{
    public static class GameEvents
    {
        // Takes two Parameters, an int and a KarmaAlignment (enum: { Evil , Good })
        // Don't need this in the inspector so can be static
        public static Action<int, Karma.KarmaAlignment> OnKarmaChange;
        // Enemy Spawner needs to use this and add to the list. Must meet have an int and a Karma.KarmaAlignment parameters

        public static event Action onMazeComplete; // Event to notify when the maze generation is complete.

        // Method to trigger the maze complete event
        public static void TriggerMazeComplete()
        {
            onMazeComplete?.Invoke(); // Invoke the event to notify that the maze generation is complete.
        }

    }
}
