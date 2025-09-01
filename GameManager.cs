using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    // Game States
    public enum GameState
    {
        MainMenu,
        CharacterSelection,
        InGame,
        Paused,
        GameOver
    }
    public GameState CurrentState { get; private set; }

    // Character References
    public PlayerCharacter CurrentPlayer { get; private set; }
    public NPCCharacter CurrentNPC { get; private set; }

    // Game Progress
    public float GameTime { get; private set; }
    public int SuccessPoints { get; private set; }
    public int InteractionLevel { get; private set; }

    public int Day { get; private set; }
    public int Hour { get; private set; }

    [System.Serializable]
    public class StoryChoice
    {
        public string Text;         // Seçenek metni
        public bool IsCorrect;      // Olumlu sona götüren seçim mi?
        public string FailMessage;  // Yanlış seçimde gösterilecek mesaj
        public int NextNodeIndex;   // Bir sonraki node'un index'i (doğruysa)
    }

    [System.Serializable]
    public class StoryNode
    {
        public string Description;      // O anki hikaye metni
        public List<StoryChoice> Choices; // 3 seçenek
        public bool IsEndOfStory;       // Son mu?
        public bool IsHappyEnding;      // Mutlu son mu?
    }

    [System.Serializable]
    public class CharacterScenario
    {
        public string CharacterName;
        public Sprite CharacterImage; // UI'de göstermek için
        public List<StoryNode> StoryNodes;
    }

    public List<CharacterScenario> CharacterScenarios; // Inspector'dan doldurulacak
    private CharacterScenario currentScenario;
    private int currentNodeIndex = 0;

    // UI referansları (örnek)
    public TextMeshProUGUI storyText;
    public List<Button> choiceButtons;

    public CharacterScenario CurrentScenario => currentScenario;

    public AudioClip nightclubTheme; // Inspector'dan atayacaksınız

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        InitializeGame();
        ShowStoryNode(0);
    }

    private void InitializeGame()
    {
        CurrentState = GameState.MainMenu;
        GameTime = 0f;
        SuccessPoints = 0;
        InteractionLevel = 0;

        CharacterScenarios = new List<CharacterScenario>
        {
            new CharacterScenario {
                CharacterName = "Alex",
                StoryNodes = new List<StoryNode> {
                    new StoryNode {
                        Description = "Alex is at the bar. What do you say?",
                        Choices = new List<StoryChoice> {
                            new StoryChoice { Text = "You look stunning tonight!", IsCorrect = true, NextNodeIndex = 1 },
                            new StoryChoice { Text = "Are you waiting for someone?", IsCorrect = false, FailMessage = "Alex ignores you. Rejected!" },
                            new StoryChoice { Text = "Nice shoes, wanna date?", IsCorrect = false, FailMessage = "Alex laughs at you. Rejected!" }
                        }
                    },
                    new StoryNode {
                        Description = "She smiles. What's next?",
                        Choices = new List<StoryChoice> {
                            new StoryChoice { Text = "Can I buy you a drink?", IsCorrect = true, NextNodeIndex = 2 },
                            new StoryChoice { Text = "You must be bored.", IsCorrect = false, FailMessage = "Alex rolls her eyes. Rejected!" },
                            new StoryChoice { Text = "Let's get out of here.", IsCorrect = false, FailMessage = "Too fast! Alex leaves. Rejected!" }
                        }
                    },
                    new StoryNode {
                        Description = "You and Alex talk and laugh. She invites you to her place.",
                        Choices = new List<StoryChoice>(),
                        IsEndOfStory = true,
                        IsHappyEnding = true
                    }
                }
            },
            new CharacterScenario {
                CharacterName = "Mia",
                StoryNodes = new List<StoryNode> {
                    // Mia için farklı node ve seçenekler
                }
            }
        };
    }

    public void StartNewGame()
    {
        CurrentState = GameState.CharacterSelection;
        // Initialize character selection UI
    }

    public void SelectCharacter(int characterIndex)
    {
        currentScenario = CharacterScenarios[characterIndex];
        currentNodeIndex = 0;
        CurrentState = GameState.InGame;
        ShowStoryNode(0);
    }

    public void UpdateGameProgress(float deltaTime)
    {
        if (CurrentState == GameState.InGame)
        {
            GameTime += deltaTime;
            // Update game progress
        }
    }

    public void AddSuccessPoints(int points)
    {
        SuccessPoints += points;
        // Check for achievements or level ups
    }

    public void UpdateInteractionLevel(int level)
    {
        InteractionLevel = level;
        // Update UI and check for progression
    }

    public void PauseGame()
    {
        if (CurrentState == GameState.InGame)
        {
            CurrentState = GameState.Paused;
            Time.timeScale = 0f;
        }
    }

    public void ResumeGame()
    {
        if (CurrentState == GameState.Paused)
        {
            CurrentState = GameState.InGame;
            Time.timeScale = 1f;
        }
    }

    public void EndGame(bool success)
    {
        CurrentState = GameState.GameOver;
        // Show end game UI and stats
    }

    public void AdvanceTime(int hours)
    {
        Hour += hours;
        if (Hour >= 24)
        {
            Day += Hour / 24;
            Hour = Hour % 24;
        }
        // Update UI
        UIManager.Instance.UpdateTimer(GameTime);
    }

    public void OnShareButtonClicked()
    {
        // Real sharing requires a native plugin; here is a simulation:
        // In production, ensure you use official APIs and request user permission if needed.
        #if UNITY_EDITOR
            Debug.Log("Share action simulated! (In a real app, integrate social media sharing with user consent.)");
        #endif
    }

    public void ShowFeedbackPanel()
    {
        // Open a simple panel to get a rating (1-5) and comment from the player
        // Do not collect personal data without user consent and a privacy policy.
        #if UNITY_EDITOR
            Debug.Log("Feedback panel opened.");
        #endif
    }

    public void ShowStoryNode(int nodeIndex)
    {
        currentNodeIndex = nodeIndex;
        var node = GameManager.Instance.CurrentScenario.StoryNodes[nodeIndex];
        storyText.text = node.Description;

        for (int i = 0; i < choiceButtons.Count; i++)
        {
            if (i < node.Choices.Count)
            {
                choiceButtons[i].gameObject.SetActive(true);
                choiceButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = node.Choices[i].Text;
                int choiceIndex = i;
                choiceButtons[i].onClick.RemoveAllListeners();
                choiceButtons[i].onClick.AddListener(() => OnChoiceSelected(choiceIndex));
            }
            else
            {
                choiceButtons[i].gameObject.SetActive(false);
            }
        }
    }

    public void OnChoiceSelected(int choiceIndex)
    {
        var node = GameManager.Instance.CurrentScenario.StoryNodes[0];
        var choice = node.Choices[choiceIndex];

        if (choice.IsCorrect)
        {
            if (GameManager.Instance.CurrentScenario.StoryNodes[choice.NextNodeIndex].IsEndOfStory)
            {
                if (GameManager.Instance.CurrentScenario.StoryNodes[choice.NextNodeIndex].IsHappyEnding)
                {
                    storyText.text = "You and the girl walk into the house together, smiling. The adventure continues...";
                }
                else
                {
                    storyText.text = "The story ends here.";
                }
                foreach (var btn in choiceButtons) btn.gameObject.SetActive(false);
            }
            else
            {
                ShowStoryNode(choice.NextNodeIndex);
            }
        }
        else
        {
            storyText.text = choice.FailMessage;
            foreach (var btn in choiceButtons) btn.gameObject.SetActive(false);
        }
    }
} 