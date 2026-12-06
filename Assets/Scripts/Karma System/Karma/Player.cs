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

        // Update is called once per frame
        void Update()
        {
            if (Keyboard.current.spaceKey.isPressed)
            {
                GameEvents.TriggerMazeComplete();
            }
        }
        #endregion
    }
}
