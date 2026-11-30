using UnityEngine;

namespace KarmaSystem
{
    public class KarmaTier : MonoBehaviour
    {
        public Karma karma;

        private void OnEnable()
        {
            GameEvents.OnKarmaChange += KarmaTierChangedCallback; // Add this function to the OnKarmaChange list  
        }

        private void OnDisable()
        {
            GameEvents.OnKarmaChange -= KarmaTierChangedCallback; // Remove the function from the list of functions to run
        }

        public void KarmaTierChangedCallback(int tier, Karma.KarmaAlignment alignment)
        {
            Debug.Log(
                "KarmaTierChangedCallback: Karma tier changed. Tier " + tier + " " + alignment
            );
        }

        public void DisplayKarmaLeaning()
        {
            Debug.Log(karma.GetCurrentKarmaLeaning);
        }

        public void DisplayKarmaTier()
        {
            Debug.Log($"Tier: {karma.GetCurrentKarmaTier} {karma.GetCurrentKarmaLeaning} ");
        }

        void Update()
        {
            // DisplayKarmaLeaning();
            // DisplayKarmaTier();
            // if (karma.onKarmaChange != null) { }
        }
    }
}
