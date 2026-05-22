using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI healthText;
    private Player player;
    private GameManager localGameManager;
    [SerializeField] private GameObject GameOverUI;
    [SerializeField] private TextMeshProUGUI FinalSlay;


    // NukePart
    [SerializeField] private GameObject NUKEREADY;
    


    void Start()
    {
        localGameManager = FindAnyObjectByType<GameManager>();
        player = FindAnyObjectByType<Player>();
        
    }

    // Update is called once per frame
    void Update()
    {
        float currentHealth = player.health.GetCurrentHealth();

        healthText.text= player.health.GetCurrentHealth().ToString("F0") + "%";
        scoreText.text=localGameManager.GetCurrentScore().ToString();

        float healthPercent = Mathf.Clamp01(currentHealth / 100f);
        healthText.color = Color.Lerp(Color.red, Color.green, healthPercent);
    }

    public void GameOverScreenActivate()
    {
        GameOverUI.SetActive(true);
        FinalSlay.text = localGameManager.GetCurrentScore().ToString();
    }

    public void SetNukeReady(bool isReady)
    {
        if (NUKEREADY != null)
        NUKEREADY.SetActive(isReady);
    }

}
