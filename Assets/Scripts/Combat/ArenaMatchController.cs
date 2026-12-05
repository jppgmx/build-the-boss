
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

    private bool finished;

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

        // Aguarda o Start do VehicleAssembly concluir
        // o cálculo dos atributos da máquina.
        yield return null;

        playerHealth.SetMaxHealth(
            vehicleAssembly.MaxHealth
        );

        playerHealth.Changed += RefreshHealthBars;
        heroHealth.Changed += RefreshHealthBars;

        playerHealth.Died += OnPlayerDied;
        heroHealth.Died += OnHeroDied;

        RefreshHealthBars(playerHealth);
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
        if (uiAudioSource != null && sound != null)
        {
            uiAudioSource.PlayOneShot(sound);
        }

        // Interrompe a simulação após o resultado.
        Time.timeScale = 0f;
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
        heroHealth?.TakeDamage(25f);
    }

    [ContextMenu("Teste: causar dano ao jogador")]
    private void TestDamagePlayer()
    {
        playerHealth?.TakeDamage(25f);
    }
#endif
}
