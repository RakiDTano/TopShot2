using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTrans : MonoBehaviour
{
    [SerializeField] private MenuUIManager MenuUI;
    [SerializeField] private float TransTimer = 2f;

    private void Start()
    {
        MenuUI = FindAnyObjectByType<MenuUIManager>();
    }


    public void MenuTrans()
    {
        MenuUI.SceneTransUI(TransTimer);
        Invoke(nameof(LoadMainMenu), TransTimer);
    }

    private void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }


    public void GamePlayTrans()
    {
        MenuUI.SceneTransUI(TransTimer);
        Invoke(nameof(LoadGameplay),TransTimer);
    }


    private void LoadGameplay()
    {
        SceneManager.LoadScene("GamePlay");
    }
}