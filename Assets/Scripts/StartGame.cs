using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class StartGame : MonoBehaviour
{
    public UIDocument document;
    private Button playBtn;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        playBtn = document.rootVisualElement.Q<Button>("PlayButton");

        playBtn.clicked += LaunchGame;
    }

    private void LaunchGame()
    {
        SceneManager.LoadScene("Game");
    }
}