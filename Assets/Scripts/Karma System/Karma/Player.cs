using UnityEngine;
using UnityEngine.InputSystem;

namespace KarmaSystem
{
    public class Player : CharacterBaseClass
    {
        private Karma playerKarma;

        [SerializeField]
        private int playerJumpHeight;

        protected Karma.KarmaAlignment alignment;

        #region Unity specific functions
        void Awake()
        {
            playerKarma = GetComponent<Karma>();
        }

        void Start() { }

       
        void Update()
        {
            // Invoking the Level Builder event on space press
            if (Keyboard.current.spaceKey.isPressed)
            {
                GameEvents.TriggerMazeComplete();
            }
        }
        #endregion
    }
}
