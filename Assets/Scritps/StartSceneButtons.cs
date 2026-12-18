using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StartSceneButtons : MonoBehaviour
{
    [SerializeField] GameObject playButton;
    [SerializeField] GameObject instructionPanel;
    [SerializeField] GameObject instructionButton;
    [SerializeField] GameObject instructionPanelCloseButton;

    public void Start()
    {
        instructionPanel.SetActive(false);
    }

    public void StartGame()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene("GAME");
    }

    public void OpenInstructions()
    {
        instructionButton.SetActive(false);
        instructionPanel.SetActive(true);
    }
    public void CloseInstructions()
    {
        instructionPanel.SetActive(false);
        instructionButton.SetActive(true);
    }
}
