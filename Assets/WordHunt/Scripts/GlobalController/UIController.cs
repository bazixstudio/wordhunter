using UnityEngine;
using WorldHunt;

public class UIController : MonoBehaviour
{
    public static UIController Instance;
    [Header("UI Refrence")]
    [SerializeField] private Canvas uiMenuCanvas;
    public UIGame uiGame;

    private Canvas uiGameCanvas;
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        uiGameCanvas = uiGame.GetComponent<Canvas>();

    }
    public void ShowMenu()
    {
        uiMenuCanvas.enabled = true;
        uiGameCanvas.enabled = false;
    }
    public void ShowGame()
    {
        uiGameCanvas.enabled = true;
        uiMenuCanvas.enabled = false;
    }

}
