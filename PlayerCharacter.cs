using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;
using System.Collections;

public class PlayerCharacter : MonoBehaviour
{
    public enum PlayerType
    {
        BlondeBadBoy,
        DarkBadBoy,
        AttentionSeeker,
        Feminist,
        HasBoyfriend,
        DesperateGirl
    }

    [System.Serializable]
    public class CharacterCustomization
    {
        public PlayerType Type;
        public GameObject Model;
        public Material[] Materials;
        public GameObject[] Accessories;
    }

    public CharacterCustomization[] CustomizationOptions;
    private CharacterCustomization currentCustomization;

    // Character Stats
    public int CharismaLevel { get; private set; }
    public int ConfidenceLevel { get; private set; }
    public int StyleLevel { get; private set; }

    public string PlayerName { get; private set; }

    public AudioClip metroStationMusic;
    public AudioClip gymMusic;
    public AudioClip nightclubMusic;
    public AudioClip cafeMusic;
    public AudioClip artGalleryMusic;
    public AudioClip dimBarMusic;

    public AudioSource musicSource;

    // --- In-Game Help Panel System ---
    public GameObject helpPanel; // Assign in Unity Inspector
    public GameObject errorPanel;
    public TMPro.TextMeshProUGUI errorText;

    private void Start()
    {
        InitializeCharacter();
    }

    private void InitializeCharacter()
    {
        CharismaLevel = 5;
        ConfidenceLevel = 5;
        StyleLevel = 5;
    }

    public void SelectCharacterType(PlayerType type)
    {
        foreach (var option in CustomizationOptions)
        {
            if (option.Type == type)
            {
                currentCustomization = option;
                ApplyCustomization();
                break;
            }
        }
    }

    private void ApplyCustomization()
    {
        // Apply selected model and materials
        if (currentCustomization != null)
        {
            // Disable all models first
            foreach (var option in CustomizationOptions)
            {
                option.Model.SetActive(false);
            }

            // Enable selected model
            currentCustomization.Model.SetActive(true);

            // Apply materials
            var renderer = currentCustomization.Model.GetComponent<Renderer>();
            if (renderer != null && currentCustomization.Materials.Length > 0)
            {
                renderer.materials = currentCustomization.Materials;
            }

            // Enable selected accessories
            foreach (var accessory in currentCustomization.Accessories)
            {
                accessory.SetActive(true);
            }
        }
    }

    public void UpdateCharisma(int amount)
    {
        CharismaLevel = Mathf.Clamp(CharismaLevel + amount, 0, 10);
    }

    public void UpdateConfidence(int amount)
    {
        ConfidenceLevel = Mathf.Clamp(ConfidenceLevel + amount, 0, 10);
    }

    public void UpdateStyle(int amount)
    {
        StyleLevel = Mathf.Clamp(StyleLevel + amount, 0, 10);
    }

    public float GetSuccessModifier()
    {
        return (CharismaLevel + ConfidenceLevel + StyleLevel) / 30f;
    }

    public void SetPlayerName(string name)
    {
        PlayerName = name;
    }

    public void PlayBackgroundMusic(AudioClip clip)
    {
        if (musicSource != null && clip != null)
        {
            musicSource.Stop();
            musicSource.clip = clip;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    // Main game characters (do not include bonus-only types)
    public static List<PlayerType> GetMainGameCharacters()
    {
        return new List<PlayerType> {
            PlayerType.BlondeBadBoy,
            PlayerType.DarkBadBoy
            // Add other main game types here
            // Do NOT add AttentionSeeker or Feminist here
        };
    }

    // Bonus chapter characters (only bonus types)
    public static List<PlayerType> GetBonusChapterCharacters()
    {
        return new List<PlayerType> {
            PlayerType.AttentionSeeker,
            PlayerType.Feminist
        };
    }

    public void ShowHelpPanel()
    {
        if (helpPanel != null)
            helpPanel.SetActive(true);
    }

    public void HideHelpPanel()
    {
        if (helpPanel != null)
            helpPanel.SetActive(false);
    }

    // --- Achievement/Progress Tracker ---
    public Dictionary<string, bool> completedCharacters = new Dictionary<string, bool>();

    public void MarkCharacterCompleted(string characterName)
    {
        completedCharacters[characterName] = true;
    }

    public bool IsCharacterCompleted(string characterName)
    {
        return completedCharacters.ContainsKey(characterName) && completedCharacters[characterName];
    }

    public void ShowError(string message)
    {
        if (errorPanel != null && errorText != null)
        {
            errorPanel.SetActive(true);
            errorText.text = message;
            // 2 saniye sonra otomatik gizle
            StartCoroutine(HideErrorPanelAfterDelay(2f));
        }
    }

    private IEnumerator HideErrorPanelAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (errorPanel != null)
            errorPanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) SelectDialogueOptionByIndex(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SelectDialogueOptionByIndex(1);
    }

    public void SelectDialogueOptionByIndex(int index)
    {
        var options = DialogueManager.Instance.GetCurrentOptions();
        if (options != null && index < options.Count)
        {
            DialogueManager.Instance.SelectDialogueOption(options[index]);
        }
    }
}

public class BodyguardTrigger : MonoBehaviour
{
    public string playerTag = "Player";
    public GameObject dialoguePanel;
    public TMPro.TextMeshProUGUI dialogueText;
    public string welcomeText = "Hey, I know you! Come on in.";

    private bool triggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!triggered && other.CompareTag(playerTag))
        {
            triggered = true;
            if (dialoguePanel != null && dialogueText != null)
            {
                dialoguePanel.SetActive(true);
                dialogueText.text = welcomeText;
            }
            // Kuyruktakiler animasyon/diyalog tetiklenebilir
            // Birkaç saniye sonra kulüp içi sahneye geç
            Invoke("EnterClub", 2f);
        }
    }

    void EnterClub()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("NightclubInterior");
    }
}

public class QueueSpawner : MonoBehaviour
{
    public GameObject[] girlPrefabs;
    public GameObject[] boyPrefabs;
    public Transform queueParent;
    public int queueLength = 10;
    public float spacing = 1.2f; // Distance between characters in the queue

    void Start()
    {
        CreateQueue();
    }

    void CreateQueue()
    {
        int girls = queueLength / 2;
        int boys = queueLength - girls;
        List<GameObject> queueList = new List<GameObject>();

        for (int i = 0; i < girls; i++)
            queueList.Add(girlPrefabs[Random.Range(0, girlPrefabs.Length)]);
        for (int i = 0; i < boys; i++)
            queueList.Add(boyPrefabs[Random.Range(0, boyPrefabs.Length)]);

        // Shuffle the queue
        queueList = queueList.OrderBy(x => Random.value).ToList();

        for (int i = 0; i < queueList.Count; i++)
        {
            var person = Instantiate(queueList[i], queueParent);
            person.transform.localPosition = new Vector3(0, -i * spacing, 0);
        }
    }
}