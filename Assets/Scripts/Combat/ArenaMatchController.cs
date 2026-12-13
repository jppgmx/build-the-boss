
using System.Collections;

using TMPro;

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ArenaMatchController : MonoBehaviour
{
    [SerializeField]
    private BattlePauseController pauseController;

    [Header("Combatants")]
    [SerializeField] private Health playerHealth;
    [SerializeField] private Health heroHealth;
    [SerializeField] private VehicleAssembly vehicleAssembly;
    [SerializeField] private ArenaVehicleBuilder vehicleBuilder;

    [Header("HUD")]
    [SerializeField] private Slider playerHealthBar;
    [SerializeField] private Slider heroHealthBar;

    [Header("Result")]
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text resultText;

    [Header("Sounds")]
    [SerializeField] private AudioSource uiAudioSource;
    [SerializeField] private AudioClip victorySound;
    [SerializeField] private AudioClip defeatSound;
    [SerializeField, Min(0f)] private float resultSoundFadeOutDuration = 0.6f;

    private bool finished;
    private Coroutine resultSoundFadeRoutine;
    private float baseUiAudioVolume = -1f;

    private IEnumerator Start()
    {
        if (playerHealth == null ||
            heroHealth == null ||
            vehicleAssembly == null ||
            playerHealthBar == null ||
            heroHealthBar == null ||
            resultPanel == null ||
            resultText == null)
        {
            Debug.LogError(
                "ArenaMatchController: referências ausentes.",
                this
            );

            enabled = false;
            yield break;
        }

        Time.timeScale = 1f;
        resultPanel.SetActive(false);

        // Aguarda o Start do VehicleAssembly concluir o cálculo.
        yield return null;

        // Evita exigir uma referência manual nova no Inspector.
        if (vehicleBuilder == null)
            vehicleBuilder = vehicleAssembly.GetComponent<ArenaVehicleBuilder>();

        if (BattleSession.Grid != null &&
            (vehicleBuilder == null || !vehicleBuilder.BuildSucceeded))
        {
            AbortBattle("Não foi possível reconstruir a máquina na Arena.");
            yield break;
        }

        // Sem BattleSession.Grid, a Arena ainda pode ser testada diretamente
        // com componentes previamente colocados na cena.
        if (!vehicleAssembly.IsValid || vehicleAssembly.MaxHealth <= 0f)
        {
            AbortBattle("A montagem está com atributos inválidos.");
            yield break;
        }

        playerHealth.SetMaxHealth(
            vehicleAssembly.MaxHealth
        );

        playerHealth.Changed += RefreshHealthBars;
        heroHealth.Changed += RefreshHealthBars;

        playerHealth.Died += OnPlayerDied;
        heroHealth.Died += OnHeroDied;

        RefreshHealthBars(playerHealth);
    }

    private void AbortBattle(string reason)
    {
        Debug.LogError($"ArenaMatchController: {reason}", this);

        finished = true;
        if (pauseController != null)
            pauseController.CloseForResult();

        resultText.text = $"ERRO NA BATALHA! {reason} Volte à oficina.";
        resultPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    private void RefreshHealthBars(Health source)
    {
        playerHealthBar.value =
            playerHealth.CurrentHealth /
            playerHealth.MaxHealth;

        heroHealthBar.value =
            heroHealth.CurrentHealth /
            heroHealth.MaxHealth;
    }

    private void OnPlayerDied(Health source)
    {
        FinishBattle(false);
    }

    private void OnHeroDied(Health source)
    {
        FinishBattle(true);
    }

    private void FinishBattle(bool victory)
    {
        if (finished)
            return;

        if (pauseController != null)
        {
            pauseController.CloseForResult();
        }

        finished = true;

        resultText.text = victory
            ? "VITÓRIA! O herói foi derrotado."
            : "DERROTA! Sua máquina foi destruída.";

        AudioClip sound = victory
            ? victorySound
            : defeatSound;

        resultPanel.SetActive(true);
        PlayResultSound(sound);

        // Interrompe a simulação após o resultado.
        Time.timeScale = 0f;
    }

    private void PlayResultSound(AudioClip sound)
    {
        if (uiAudioSource == null || sound == null)
            return;

        if (resultSoundFadeRoutine != null)
        {
            StopCoroutine(resultSoundFadeRoutine);
            resultSoundFadeRoutine = null;
        }

        if (baseUiAudioVolume < 0f)
            baseUiAudioVolume = uiAudioSource.volume;
        else
            uiAudioSource.volume = baseUiAudioVolume;

        uiAudioSource.Stop();
        uiAudioSource.clip = sound;
        uiAudioSource.loop = false;
        uiAudioSource.Play();

        if (resultSoundFadeOutDuration > 0f && sound.length > 0f)
        {
            resultSoundFadeRoutine = StartCoroutine(
                FadeOutResultSound(sound.length, baseUiAudioVolume)
            );
        }
    }

    private IEnumerator FadeOutResultSound(float clipLength, float startVolume)
    {
        float pitch = Mathf.Max(0.01f, Mathf.Abs(uiAudioSource.pitch));
        float totalDuration = clipLength / pitch;
        float fadeDuration = Mathf.Min(resultSoundFadeOutDuration, totalDuration);
        float holdDuration = Mathf.Max(0f, totalDuration - fadeDuration);

        if (holdDuration > 0f)
        {
            yield return new WaitForSecondsRealtime(holdDuration);
        }

        float elapsed = 0f;

        while (elapsed < fadeDuration &&
               uiAudioSource != null &&
               uiAudioSource.isPlaying)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(elapsed / fadeDuration);
            uiAudioSource.volume = Mathf.Lerp(startVolume, 0f, progress);
            yield return null;
        }

        if (uiAudioSource != null)
        {
            uiAudioSource.Stop();
            uiAudioSource.volume = startVolume;
        }

        resultSoundFadeRoutine = null;
    }

    public void ReturnToWorkshop()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Workshop");
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
        {
            playerHealth.Changed -= RefreshHealthBars;
            playerHealth.Died -= OnPlayerDied;
        }

        if (heroHealth != null)
        {
            heroHealth.Changed -= RefreshHealthBars;
            heroHealth.Died -= OnHeroDied;
        }
    }

#if UNITY_EDITOR
    [ContextMenu("Teste: causar dano ao herói")]
    private void TestDamageHero()
    {
        if (heroHealth != null)
            heroHealth.TakeDamage(25f);
    }

    [ContextMenu("Teste: causar dano ao jogador")]
    private void TestDamagePlayer()
    {
        if (playerHealth != null)
            playerHealth.TakeDamage(25f);
    }
#endif
}
