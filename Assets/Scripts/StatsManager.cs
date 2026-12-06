using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KarmaSystem
{
    public class StatsManager : MonoBehaviour
    {
        [SerializeField]
        private Slider HealthBar;

        [SerializeField]
        public Slider GoodKarmaBar;

        [SerializeField]
        public Slider BadKarmaBar;

        [SerializeField]
        private Player player;

        [SerializeField]
        private int playerLevel;

        [SerializeField]
        private Karma playerKarma;

        [SerializeField]
        private float playerSpeed;

        [SerializeField]
        private Slider GoodSlider;

        [SerializeField]
        private Slider BadSlider;

        public TextMeshProUGUI playerLevelUiText;
        public TextMeshProUGUI GoodKarmaUiText;
        public TextMeshProUGUI BadKarmaUiText;
    }
}
