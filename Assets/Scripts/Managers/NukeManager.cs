using UnityEngine;

public class NukeManager : MonoBehaviour
{
    public static NukeManager Instance { get; private set; }

    [SerializeField] private int requiredPickups = 3;

    private int nukePickups;
    private UIManager uiManager;

    public bool IsNukeReady => nukePickups == requiredPickups;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        uiManager = FindAnyObjectByType<UIManager>();
        UpdateUI();
    }

    public void AddNukePickup()
    {
        nukePickups = Mathf.Clamp(nukePickups + 1, 0, requiredPickups);
        UpdateUI();
    }

    public bool TryConsumeNuke()
    {
        if (nukePickups != requiredPickups) return false;

        nukePickups = 0;
        UpdateUI();
        return true;
    }

    private void UpdateUI()
    {
        if (uiManager != null)
            uiManager.SetNukeReady(nukePickups == requiredPickups);
    }
}