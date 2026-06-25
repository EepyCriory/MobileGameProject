using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuMainButtons : MonoBehaviour
{
    #region Fields
    [Header("Buttons")]
    [SerializeField] private Button _btnStart;
    [SerializeField] private Button _btnExit;
	#endregion

	#region Unity Callbacks
    void Start()
    {
        _btnExit.onClick.AddListener(ExitGame);
        _btnStart.onClick.AddListener(StartGame);
    }
    #endregion

    #region Private  Methods
    private void StartGame()
	{
		SceneManager.LoadScene("MainGame");
	}

    private void ExitGame()
    {
        Application.Quit();
    }
    #endregion
}
