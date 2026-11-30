using KarmaSystem;
using UnityEngine;

namespace KarmaSystem
{
    public class Player : CharacterBaseClass
    {
        private Karma playerKarma;

        private Karma.KarmaAlignment alignment;

        [SerializeField]
        private int playerJumpHeight;

        public override void DealDamage(int amount) { }

        public override void TakeDamage(int amount)
        {
            health = Mathf.Clamp(health - amount, 0, maxHealth);
        }

        public override void Heal(int amount)
        {
            health = Mathf.Clamp(health + amount, 0, maxHealth);
        }

        #region Unity specific functions
        void Awake()
        {
            // I do not need these here.
            playerKarma = GetComponent<Karma>();
        }

        void Start()
        {
            Debug.Log(playerKarma.GetCurrentKarmaValue);
            Debug.Log(playerKarma.GetCurrentKarmaLeaning);
            Debug.Log(playerKarma.GetCurrentKarmaTier);
        }

        // Update is called once per frame
        void Update()
        {
            // if player touches green cube
            // AddKarma()
        }

        // ========== USE THIS FOR WHEN THE PLAYER SAVES A CHARACTER ==================
        // private void OnCollisionEnter(Collision collision)
        // {
        //     if (collision.gameObject.tag == "GoodAct")
        //     {
        //         statsManager.UpdateGoodAct(collision);
        //     }
        //     if (collision.gameObject.tag == "BadAct")
        //     {
        //         statsManager.UpdateBadAct(collision);
        //     }
        //     if (collision.gameObject.tag == "BigBadAct")
        //     {
        //         statsManager.UpdateBigBadAct(collision);
        //     }

        //     if (collision.gameObject.tag == "Neutral")
        //     {
        //         return;
        //     }
        // }
        #endregion
    }
}
