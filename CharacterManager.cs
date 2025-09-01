using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;

public class CharacterManager : MonoBehaviour
{
    public static CharacterManager Instance { get; private set; }

    // Character Types
    public enum CharacterType
    {
        WildType,
        GoodGirl,
        CareerWoman,
        ArtisticSoul,
        Athletic,
        MysteriousGirl
    }

    // Character Stats
    [System.Serializable]
    public class CharacterStats
    {
        public int InterestLevel;
        public int TrustLevel;
        public int CompatibilityLevel;
        public int RejectionThreshold;
        public CharacterType CharacterType;
    }

    // Character Data
    private Dictionary<CharacterType, CharacterStats> characterStats = new Dictionary<CharacterType, CharacterStats>();
    private CharacterType currentNPCType;

    private Dictionary<CharacterManager.CharacterType, Dictionary<DialogueManager.DialogueCategory, List<DialogueManager.DialogueOption>>> dialogueOptions
        = new Dictionary<CharacterManager.CharacterType, Dictionary<DialogueManager.DialogueCategory, List<DialogueManager.DialogueOption>>>();

    [System.Serializable]
    public class DialogueOptionList
    {
        public List<DialogueManager.DialogueOption> Opening = new List<DialogueManager.DialogueOption>();
        public List<DialogueManager.DialogueOption> Premise = new List<DialogueManager.DialogueOption>();
        public List<DialogueManager.DialogueOption> Qualification = new List<DialogueManager.DialogueOption>();
        public List<DialogueManager.DialogueOption> Narrative = new List<DialogueManager.DialogueOption>();
        public List<DialogueManager.DialogueOption> Sexualization = new List<DialogueManager.DialogueOption>();
        public List<DialogueManager.DialogueOption> Close = new List<DialogueManager.DialogueOption>();
    }

    public Sprite wildTypeBackground;
    public Sprite goodGirlBackground;
    public Sprite careerWomanBackground;
    public Sprite artisticSoulBackground;
    public Sprite athleticBackground;

    public Image backgroundImage; // UI'da arka plan için

    public Dictionary<string, bool> completedScenarios = new Dictionary<string, bool>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeCharacterStats();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeCharacterStats()
    {
        foreach (CharacterType type in System.Enum.GetValues(typeof(CharacterType)))
        {
            characterStats[type] = new CharacterStats
            {
                InterestLevel = 0,
                TrustLevel = 0,
                CompatibilityLevel = 0,
                RejectionThreshold = Random.Range(5, 8),
                CharacterType = type
            };
        }
    }

    public void SelectNPCType(CharacterType type)
    {
        currentNPCType = type;
        ResetCharacterStats(type);
    }

    private void ResetCharacterStats(CharacterType type)
    {
        if (characterStats.ContainsKey(type))
        {
            characterStats[type].InterestLevel = 0;
            characterStats[type].TrustLevel = 0;
            characterStats[type].CompatibilityLevel = 0;
            characterStats[type].RejectionThreshold = Random.Range(5, 8);
        }
    }

    public void UpdateInterestLevel(int amount)
    {
        if (characterStats.ContainsKey(currentNPCType))
        {
            characterStats[currentNPCType].InterestLevel = Mathf.Clamp(
                characterStats[currentNPCType].InterestLevel + amount,
                0,
                10
            );
        }
    }

    public void UpdateTrustLevel(int amount)
    {
        if (characterStats.ContainsKey(currentNPCType))
        {
            characterStats[currentNPCType].TrustLevel = Mathf.Clamp(
                characterStats[currentNPCType].TrustLevel + amount,
                0,
                10
            );
        }
    }

    public void UpdateCompatibilityLevel(int amount)
    {
        if (characterStats.ContainsKey(currentNPCType))
        {
            characterStats[currentNPCType].CompatibilityLevel = Mathf.Clamp(
                characterStats[currentNPCType].CompatibilityLevel + amount,
                0,
                10
            );
        }
    }

    public bool CheckRejection()
    {
        if (characterStats.ContainsKey(currentNPCType))
        {
            return characterStats[currentNPCType].InterestLevel < characterStats[currentNPCType].RejectionThreshold;
        }
        return false;
    }

    public CharacterStats GetCurrentCharacterStats()
    {
        if (characterStats.ContainsKey(currentNPCType))
        {
            return characterStats[currentNPCType];
        }
        return null;
    }

    public float GetSuccessChance()
    {
        if (characterStats.ContainsKey(currentNPCType))
        {
            var stats = characterStats[currentNPCType];
            return (stats.InterestLevel + stats.TrustLevel + stats.CompatibilityLevel) / 30f;
        }
        return 0f;
    }

    public void OnChoiceSelected(int choiceIndex)
    {
        var node = currentScenario.StoryNodes[currentNodeIndex];
        var choice = node.Choices[choiceIndex];

        if (choice.IsCorrect)
        {
            if (currentScenario.StoryNodes[choice.NextNodeIndex].IsEndOfStory)
            {
                if (currentScenario.StoryNodes[choice.NextNodeIndex].IsHappyEnding)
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
            // Show fail message briefly, then restart from the beginning
            StartCoroutine(ShowFailAndRestart(choice.FailMessage));
        }
    }

    private IEnumerator ShowFailAndRestart(string failMessage)
    {
        storyText.text = failMessage;
        foreach (var btn in choiceButtons) btn.gameObject.SetActive(false);
        yield return new WaitForSeconds(2f); // 2 saniye bekle
        ShowStoryNode(0); // Senaryoyu başa al
    }

    public void SetBackgroundForCharacter(string characterType)
    {
        switch(characterType)
        {
            case "WildType":
                backgroundImage.sprite = wildTypeBackground;
                break;
            case "GoodGirl":
                backgroundImage.sprite = goodGirlBackground;
                break;
            case "CareerWoman":
                backgroundImage.sprite = careerWomanBackground;
                break;
            case "ArtisticSoul":
                backgroundImage.sprite = artisticSoulBackground;
                break;
            case "Athletic":
                backgroundImage.sprite = athleticBackground;
                break;
        }
    }

    public void MarkScenarioCompleted(string characterName)
    {
        completedScenarios[characterName] = true;

        if (AllScenariosCompleted())
        {
            // Show "Bonus Nightclub Chapter Unlocked!" UI
            // Enable bonus chapter button
        }
    }

    public bool AllScenariosCompleted()
    {
        foreach (var entry in completedScenarios)
            if (!entry.Value) return false;
        return true;
    }

    private void InitializeDialogueOptions()
    {
        foreach (var category in System.Enum.GetValues(typeof(DialogueManager.DialogueCategory)))
        {
            if ((DialogueManager.DialogueCategory)category != DialogueManager.DialogueCategory.Opening)
            {
                dialogueOptions[CharacterManager.CharacterType.X][(DialogueManager.DialogueCategory)category].Clear();
            }
        }
    }
} 