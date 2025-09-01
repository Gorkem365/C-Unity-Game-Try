using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("UI Panels")]
    public GameObject mainMenuPanel;
    public GameObject characterSelectionPanel;
    public GameObject gameplayPanel;
    public GameObject dialoguePanel;
    public GameObject pausePanel;
    public GameObject gameOverPanel;
    public GameObject happyEndingPanel;
    public GameObject characterResponsePanel;

    [Header("Dialogue UI")]
    public Transform dialogueOptionsContainer;
    public GameObject dialogueOptionPrefab;
    public TextMeshProUGUI npcNameText;
    public TextMeshProUGUI dialogueText;
    public Image npcPortrait;

    [Header("Stats UI")]
    public Slider interestSlider;
    public Slider trustSlider;
    public Slider compatibilitySlider;
    public TextMeshProUGUI successChanceText;
    public TextMeshProUGUI timerText;

    [Header("Character Selection UI")]
    public Transform characterSelectionContainer;
    public GameObject characterButtonPrefab;
    public TMP_InputField nameInputField;
    public UnityEngine.UI.Button confirmNameButton;

    [Header("Music")]
    public AudioSource musicSource;
    public AudioClip introMusic;
    public AudioClip rejectedLoopMusic;
    public AudioClip transitionalMusic;
    public AudioClip successJingle;
    public AudioClip sceneCompleteMusic;
    public AudioClip stingerMusic;
    public AudioClip tagMusic;

    public TMPro.TMP_Text happyEndingText;
    public TMPro.TMP_Text gameOverText;
    public TMPro.TMP_Text characterResponseText;

    private GameObject[] allPanels;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            allPanels = new GameObject[] {
                mainMenuPanel, characterSelectionPanel, gameplayPanel,
                dialoguePanel, pausePanel, gameOverPanel, happyEndingPanel, characterResponsePanel
            };
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        HideAllPanels();
        mainMenuPanel.SetActive(true);
        // Intro müziğini başlat
        if (musicSource != null && introMusic != null)
        {
            musicSource.clip = introMusic;
            if (!musicSource.isPlaying)
                musicSource.Play();
        }
    }

    public void ShowCharacterSelection()
    {
        HideAllPanels();
        characterSelectionPanel.SetActive(true);
        SetupCharacterSelection();
    }

    private void SetupCharacterSelection()
    {
        // Temizle
        foreach (Transform child in characterSelectionContainer)
        {
            Destroy(child.gameObject);
        }

        // Input ve onay butonunu aktif et
        if (nameInputField != null) nameInputField.gameObject.SetActive(true);
        if (confirmNameButton != null) confirmNameButton.gameObject.SetActive(true);

        // Onay butonuna listener ekle
        confirmNameButton.onClick.RemoveAllListeners();
        confirmNameButton.onClick.AddListener(OnNameConfirmed);
    }

    private void OnNameConfirmed()
    {
        string playerName = nameInputField != null ? nameInputField.text : "";
        var player = FindFirstObjectByType<PlayerCharacter>();
        if (player != null)
        {
            player.SetPlayerName(playerName);
            player.SelectCharacterType(PlayerCharacter.PlayerType.BlondeBadBoy);
        }
        // GameManager'a bildir ve oyunu başlat
        GameManager.Instance.SelectCharacter(0); // 0: BlondeBadBoy
        ShowGameplay();
        // Input ve butonu gizle
        if (nameInputField != null) nameInputField.gameObject.SetActive(false);
        if (confirmNameButton != null) confirmNameButton.gameObject.SetActive(false);
    }

    public void ShowGameplay()
    {
        HideAllPanels();
        gameplayPanel.SetActive(true);
        dialoguePanel.SetActive(true);
    }

    public void ShowPauseMenu()
    {
        pausePanel.SetActive(true);
    }

    public void ShowGameOver(bool success)
    {
        HideAllPanels();
        gameOverPanel.SetActive(true);
        // Update game over screen with stats
        // Rejected loop müziği başlat
        if (!success && musicSource != null && rejectedLoopMusic != null)
        {
            musicSource.Stop();
            musicSource.clip = rejectedLoopMusic;
            musicSource.loop = true;
            musicSource.Play();
        }
        else if (success && musicSource != null)
        {
            musicSource.loop = false;
        }
    }

    public void ShowHappyEnding(string message)
    {
        HideAllPanels();
        if (happyEndingPanel != null) happyEndingPanel.SetActive(true);
        if (happyEndingText != null) happyEndingText.text = message;
        PlaySceneCompleteMusic();
    }

    public void ShowGameOverWithMessage(string message)
    {
        HideAllPanels();
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (gameOverText != null) gameOverText.text = message;
        PlayRejectedLoopMusic();
    }

    public void ShowCharacterResponse(string text)
    {
        if (characterResponsePanel != null) characterResponsePanel.SetActive(true);
        if (characterResponseText != null) characterResponseText.text = text;
    }

    private void HideAllPanels()
    {
        if (allPanels != null)
        {
            foreach (var panel in allPanels)
            {
                if (panel != null)
                    panel.SetActive(false);
            }
        }
    }

    public void UpdateDialogueOptions(List<DialogueManager.DialogueOption> options)
    {
        // Clear existing options
        foreach (Transform child in dialogueOptionsContainer)
        {
            Destroy(child.gameObject);
        }

        // Create new option buttons
        foreach (var option in options)
        {
            GameObject optionButton = Instantiate(dialogueOptionPrefab, dialogueOptionsContainer);
            var buttonText = optionButton.GetComponentInChildren<TextMeshProUGUI>();
            buttonText.text = option.Text;

            // Add click handler
            var button = optionButton.GetComponent<Button>();
            button.onClick.AddListener(() => OnDialogueOptionSelected(option));
        }
    }

    private void OnDialogueOptionSelected(DialogueManager.DialogueOption option)
    {
        DialogueManager.Instance.SelectDialogueOption(option);
    }

    public void UpdateStats(float interest, float trust, float compatibility)
    {
        if (interestSlider != null) interestSlider.value = interest;
        if (trustSlider != null) trustSlider.value = trust;
        if (compatibilitySlider != null) compatibilitySlider.value = compatibility;
    }

    public void UpdateSuccessChance(float chance)
    {
        if (successChanceText != null)
            successChanceText.text = $"Success Chance: {(chance * 100):F1}%";
    }

    public void UpdateTimer(float time)
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(time / 60);
            int seconds = Mathf.FloorToInt(time % 60);
            timerText.text = $"{minutes:00}:{seconds:00}";
        }
    }

    public void UpdateNPCInfo(string name, Sprite portrait)
    {
        if (npcNameText != null)
            npcNameText.text = name;
        if (portrait != null && npcPortrait != null)
        {
            npcPortrait.sprite = portrait;
        }
    }

    public void UpdateDialogueText(string text)
    {
        if (dialogueText != null)
            dialogueText.text = text;
    }

    /// <summary>
    /// Geçiş (transitional) müziğini başlatır. Başka bir müzik başlamadan önce çağrılabilir.
    /// </summary>
    public void PlayTransitionalMusic()
    {
        if (musicSource != null && transitionalMusic != null)
        {
            musicSource.Stop();
            musicSource.clip = transitionalMusic;
            musicSource.loop = false;
            musicSource.Play();
        }
    }

    /// <summary>
    /// Başarılı diyalog sonrası kısa bir başarı müziği çalar.
    /// </summary>
    public void PlaySuccessJingle()
    {
        if (musicSource != null && successJingle != null)
        {
            musicSource.Stop();
            musicSource.clip = successJingle;
            musicSource.loop = false;
            musicSource.Play();
        }
    }

    /// <summary>
    /// Sahne başarıyla tamamlandığında çalacak bitiş müziği.
    /// </summary>
    public void PlaySceneCompleteMusic()
    {
        if (musicSource != null && sceneCompleteMusic != null)
        {
            musicSource.Stop();
            musicSource.clip = sceneCompleteMusic;
            musicSource.loop = false;
            musicSource.Play();
        }
    }

    /// <summary>
    /// Lokasyon veya önemli olaylarda kısa stinger müziği çalar.
    /// </summary>
    public void PlayStingerMusic()
    {
        if (musicSource != null && stingerMusic != null)
        {
            musicSource.Stop();
            musicSource.clip = stingerMusic;
            musicSource.loop = false;
            musicSource.Play();
        }
    }

    /// <summary>
    /// Sahne veya level sonunda kısa bir tag müziği çalar.
    /// </summary>
    public void PlayTagMusic()
    {
        if (musicSource != null && tagMusic != null)
        {
            musicSource.Stop();
            musicSource.clip = tagMusic;
            musicSource.loop = false;
            musicSource.Play();
        }
    }

    public void PlayRejectedLoopMusic()
    {
        if (musicSource != null && rejectedLoopMusic != null)
        {
            musicSource.Stop();
            musicSource.clip = rejectedLoopMusic;
            musicSource.loop = true;
            musicSource.Play();
        }
    }
} 