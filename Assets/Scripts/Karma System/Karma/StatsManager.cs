using KarmaSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
    private int playerKarmaTier;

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

    void UpdateBadKarma()
    {
        // playerKarma.AddKarma(Karma.KarmaAlignment.Evil, 50);
        // BadSlider.value = playerKarma.GetCurrentKarmaValue;
    }

    #region Unity Specific functions
    void Awake() { }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // DisplayKarmaStats();
        playerLevelUiText.text = $"Level: {playerKarmaTier.ToString()}";
    }

    // Update is called once per frame
    void Update()
    {
        
        // playerKarma.AddKarma(Karma.KarmaAlignment.Evil, 50);
    }
    #endregion
}
