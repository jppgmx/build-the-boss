
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [SerializeField]
    private string workshopScene = "Workshop";

    private void Awake()
    {
        // Evita retornar ao menu com o jogo pausado.
        Time.timeScale = 1f;
    }

    public void Play()
    {
        // Inicia uma nova tentativa.
        BattleSession.Clear();

        Time.timeScale = 1f;
        SceneManager.LoadScene(workshopScene);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        Debug.Log("Sair do jogo (teste no Editor).");
#else
        Application.Quit();
#endif
    }
}
