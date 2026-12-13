
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class BattlePauseController : MonoBehaviour
{
    [Header("Input")]
    [SerializeField]
    private InputActionReference pauseAction;

    [Header("Interface")]
    [SerializeField]
    private GameObject pauseOverlay;

    [SerializeField]
    private GameObject resultOverlay;

    [Header("Scenes")]
    [SerializeField]
    private string workshopScene = "Workshop";

    public bool IsPaused { get; private set; }

    private void Awake()
    {
        if (pauseOverlay == null ||
            pauseAction == null ||
            pauseAction.action == null ||
            resultOverlay == null)
        {
            Debug.LogError(
                "BattlePauseController: configure as referências.",
                this
            );

            enabled = false;
            return;
        }

        pauseOverlay.SetActive(false);
        IsPaused = false;
    }

    private void OnEnable()
    {
        if (pauseAction == null || pauseAction.action == null)
            return;

        pauseAction.action.performed += OnPausePressed;
        pauseAction.action.Enable();
    }

    private void OnDisable()
    {
        if (pauseAction == null || pauseAction.action == null)
            return;

        pauseAction.action.performed -= OnPausePressed;
        pauseAction.action.Disable();
    }

    private void OnPausePressed(
        InputAction.CallbackContext context)
    {
        // O resultado da partida tem prioridade.
        if (resultOverlay.activeInHierarchy)
            return;

        TogglePause();
    }

    public void TogglePause()
    {
        if (resultOverlay.activeInHierarchy)
            return;

        if (IsPaused)
            Resume();
        else
            Pause();
    }

    public void Pause()
    {
        if (IsPaused ||
            resultOverlay.activeInHierarchy)
            return;

        IsPaused = true;

        pauseOverlay.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        if (!IsPaused)
            return;

        IsPaused = false;

        pauseOverlay.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ExitToWorkshop()
    {
        // Restaurar o tempo ANTES de carregar a cena.
        IsPaused = false;
        Time.timeScale = 1f;

        SceneManager.LoadScene(workshopScene);
    }

    public void CloseForResult()
    {
        // Fecha o menu, mas não retoma o tempo.
        // O ArenaMatchController cuidará do resultado.
        IsPaused = false;
        pauseOverlay.SetActive(false);
    }

    private void OnDestroy()
    {
        if (IsPaused)
            Time.timeScale = 1f;
    }
}
