using UnityEngine;
using System.Collections.Generic;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    // Dialogue Categories
    public enum DialogueCategory
    {
        Opening,
        Premise,
        Qualification,
        Narrative,
        Sexualization,
        Close,
        CandlelitAntiqueShop,
        Intimacy
    }

    // Dialogue Option Structure
    [System.Serializable]
    public class DialogueOption
    {
        public string Text;
        public float SuccessChance;
        public int InterestChange;
        public int TrustChange;
        public int CompatibilityChange;
        public DialogueCategory Category;
    }

    // Dialogue Data
    private Dictionary<CharacterManager.CharacterType, Dictionary<DialogueCategory, List<DialogueOption>>> dialogueOptions;
    private DialogueCategory currentCategory;
    private List<DialogueOption> currentOptions;
    private Dictionary<DialogueCategory, int> wrongChoiceCounter = new Dictionary<DialogueCategory, int>();
    private int correctChoicesInCurrentCategory = 0;
    private DialogueCategory[] dialogueSequence;
    private int currentDialogueIndex = 0;
    private Dictionary<CharacterManager.CharacterType, Dictionary<DialogueCategory, List<string>>> characterQuestions = new Dictionary<CharacterManager.CharacterType, Dictionary<DialogueCategory, List<string>>>();
    private Dictionary<CharacterManager.CharacterType, Dictionary<DialogueCategory, List<List<DialogueOption>>>> followUpOptions = new Dictionary<CharacterManager.CharacterType, Dictionary<DialogueCategory, List<List<DialogueOption>>>>();
    private Dictionary<CharacterManager.CharacterType, Dictionary<DialogueCategory, List<List<string>>>> followUpResponses = new Dictionary<CharacterManager.CharacterType, Dictionary<DialogueCategory, List<List<string>>>>();
    private Dictionary<CharacterManager.CharacterType, Dictionary<DialogueCategory, List<string>>> rejectedResponses = new Dictionary<CharacterManager.CharacterType, Dictionary<DialogueCategory, List<string>>>();

    // Örnek placeholderlar:
    public GameObject happyEndingPanel;
    public UnityEngine.UI.Text happyEndingText;
    public GameObject gameOverPanel;
    public UnityEngine.UI.Text gameOverText;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeDialogueSystem();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeDialogueSystem()
    {
        dialogueOptions = new Dictionary<CharacterManager.CharacterType, Dictionary<DialogueCategory, List<DialogueOption>>>();
        
        foreach (CharacterManager.CharacterType type in System.Enum.GetValues(typeof(CharacterManager.CharacterType)))
        {
            dialogueOptions[type] = new Dictionary<DialogueCategory, List<DialogueOption>>();
            foreach (DialogueCategory category in System.Enum.GetValues(typeof(DialogueCategory)))
            {
                dialogueOptions[type][category] = new List<DialogueOption>();
            }
        }

        // rejectedResponses'u doldur
        rejectedResponses = new Dictionary<CharacterManager.CharacterType, Dictionary<DialogueCategory, List<string>>>();
        foreach (CharacterManager.CharacterType type in System.Enum.GetValues(typeof(CharacterManager.CharacterType)))
        {
            rejectedResponses[type] = new Dictionary<DialogueCategory, List<string>>();
            foreach (DialogueCategory category in System.Enum.GetValues(typeof(DialogueCategory)))
            {
                rejectedResponses[type][category] = new List<string> { "She looks away, uninterested.", "She ignores you." };
            }
        }

        // dialogueSequence'u doldur
        dialogueSequence = new DialogueCategory[] {
            DialogueCategory.Opening,
            DialogueCategory.Premise,
            DialogueCategory.Qualification,
            DialogueCategory.Narrative,
            DialogueCategory.Sexualization,
            DialogueCategory.Intimacy,
            DialogueCategory.Close
        };

        LoadDialogueOptions();
    }

    private void LoadDialogueOptions()
    {
        // WildType
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Opening].Clear();
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Opening].Add(new DialogueOption { Text = "I love your look, so I had to come over and find out if you're as cool as your look suggests", SuccessChance = 0.7f, InterestChange = 2, TrustChange = 1, CompatibilityChange = 0, Category = DialogueCategory.Opening });
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Opening].Add(new DialogueOption { Text = "You look like trouble in the most adorable way", SuccessChance = 0.6f, InterestChange = 1, TrustChange = 0, CompatibilityChange = 1, Category = DialogueCategory.Opening });
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Opening].Add(new DialogueOption { Text = "You look so New York", SuccessChance = 0.5f, InterestChange = 1, TrustChange = 0, CompatibilityChange = 1, Category = DialogueCategory.Opening });
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Opening].Add(new DialogueOption { Text = "Hey, you looked bored over here, so I thought I'd come over and amuse... myself ;)", SuccessChance = 0.6f, InterestChange = 1, TrustChange = 0, CompatibilityChange = 1, Category = DialogueCategory.Opening });
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Opening].Add(new DialogueOption { Text = "Sorry, I saw you looking at me, so I had to come over and say hi.", SuccessChance = 0.5f, InterestChange = 1, TrustChange = 0, CompatibilityChange = 1, Category = DialogueCategory.Opening });
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Opening].Add(new DialogueOption { Text = "Did you really just do that?!", SuccessChance = 0.5f, InterestChange = 1, TrustChange = 0, CompatibilityChange = 1, Category = DialogueCategory.Opening });
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Premise].Clear();
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Premise].Add(new DialogueOption { Text = "You and I are not going to get along... or are we?", SuccessChance = 0.7f, InterestChange = 2, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Premise });
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Premise].Add(new DialogueOption { Text = "I think you might be the girl my mother warned me about", SuccessChance = 0.7f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 0, Category = DialogueCategory.Premise });
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Premise].Add(new DialogueOption { Text = "Part of me loves you and part of me hates you", SuccessChance = 0.6f, InterestChange = 1, TrustChange = 2, CompatibilityChange = 0, Category = DialogueCategory.Premise });
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Premise].Add(new DialogueOption { Text = "Do you know what I love about you... absolutely nothing ;)... just kidding", SuccessChance = 0.5f, InterestChange = 0, TrustChange = 1, CompatibilityChange = 2, Category = DialogueCategory.Premise });
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Premise].Add(new DialogueOption { Text = "Please stop being so cute, it's distracting", SuccessChance = 0.5f, InterestChange = 0, TrustChange = 1, CompatibilityChange = 2, Category = DialogueCategory.Premise });
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Qualification].Clear();
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Qualification].Add(new DialogueOption { Text = "Please tell me you're not one of those (insert type) people", SuccessChance = 0.6f, InterestChange = 1, TrustChange = 2, CompatibilityChange = 0, Category = DialogueCategory.Qualification });
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Qualification].Add(new DialogueOption { Text = "You're not so bad to talk to... are you also (insert trait/characteristic you like in a girl)", SuccessChance = 0.5f, InterestChange = 0, TrustChange = 1, CompatibilityChange = 2, Category = DialogueCategory.Qualification });
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Qualification].Add(new DialogueOption { Text = "What am I going to find out about you in about an hour that's going to totally convince me you're a bad idea?", SuccessChance = 0.5f, InterestChange = 0, TrustChange = 1, CompatibilityChange = 2, Category = DialogueCategory.Qualification });
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Qualification].Add(new DialogueOption { Text = "You're cute, but what have you got going for you besides your looks that will keep me intrigued", SuccessChance = 0.5f, InterestChange = 0, TrustChange = 1, CompatibilityChange = 2, Category = DialogueCategory.Qualification });
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Qualification].Add(new DialogueOption { Text = "If you were me, would you date you?", SuccessChance = 0.5f, InterestChange = 0, TrustChange = 1, CompatibilityChange = 2, Category = DialogueCategory.Qualification });
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Narrative].Clear();
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Narrative].Add(new DialogueOption { Text = "Wow, I can't believe I just met you, it feels like so much longer...", SuccessChance = 0.7f, InterestChange = 1, TrustChange = 0, CompatibilityChange = 2, Category = DialogueCategory.Narrative });
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Narrative].Add(new DialogueOption { Text = "I'm really enjoying this, but I don't think we should make the sex tonight.", SuccessChance = 0.6f, InterestChange = 0, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Narrative });
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Narrative].Add(new DialogueOption { Text = "Where did you even come from? I wasn't planning on meeting anyone tonight", SuccessChance = 0.5f, InterestChange = 0, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Narrative });
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Narrative].Add(new DialogueOption { Text = "Tell me something about you that would surprise me", SuccessChance = 0.5f, InterestChange = 0, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Narrative });
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Narrative].Add(new DialogueOption { Text = "I don't normally tell this to someone I just met but (personal story)", SuccessChance = 0.5f, InterestChange = 0, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Narrative });
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Narrative].Add(new DialogueOption { Text = "Please don't fall in love with me... I'm bad news ;)", SuccessChance = 0.5f, InterestChange = 0, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Narrative });
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Sexualization].Add(new DialogueOption { Text = "Your gaze is as impressive as your art.", SuccessChance = 0.5f, InterestChange = 1, TrustChange = 0, CompatibilityChange = 2, Category = DialogueCategory.Sexualization });
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Sexualization].Add(new DialogueOption { Text = "I'd love to paint with you someday.", SuccessChance = 0.6f, InterestChange = 2, TrustChange = 0, CompatibilityChange = 1, Category = DialogueCategory.Sexualization });
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Close].Clear();
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Close].Add(new DialogueOption { Text = "It was nice talking to you, what's your #?", SuccessChance = 0.8f, InterestChange = 1, TrustChange = 2, CompatibilityChange = 1, Category = DialogueCategory.Close });
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Close].Add(new DialogueOption { Text = "Can I trust you? Okay, in that case we can hang out for a while longer I guess...", SuccessChance = 0.7f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close });
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Close].Add(new DialogueOption { Text = "You can come in, but I have to get up early in the morning, so it's just for a little bit", SuccessChance = 0.6f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close });
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Close].Add(new DialogueOption { Text = "I'm actually going the same way... I'll split a cab/uber with you if you promise to behave on the way", SuccessChance = 0.5f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close });
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Close].Add(new DialogueOption { Text = "Sounds good, what does your schedule look like this week?", SuccessChance = 0.5f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close });
        dialogueOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Close].Add(
            new DialogueOption { 
                Text = "Hmm... so if we wanted to continue this, how would we do that?", 
                SuccessChance = 0.5f, 
                InterestChange = 1, 
                TrustChange = 1, 
                CompatibilityChange = 1, 
                Category = DialogueCategory.Close 
            }
        );

        // GoodGirl
        dialogueOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Opening].Add(new DialogueOption {
            Text = "Hey, I see you're studying! What are you working on today?",
            SuccessChance = 0.8f, InterestChange = 2, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Opening });
        dialogueOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Opening].Add(new DialogueOption {
            Text = "Your smile brightens up the day.",
            SuccessChance = 0.6f, InterestChange = 1, TrustChange = 0, CompatibilityChange = 1, Category = DialogueCategory.Opening });
        dialogueOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Premise].Add(new DialogueOption {
            Text = "What's your favorite childhood memory?",
            SuccessChance = 0.8f, InterestChange = 2, TrustChange = 1, CompatibilityChange = 0, Category = DialogueCategory.Premise });
        dialogueOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Premise].Add(new DialogueOption {
            Text = "What do you value most in life?",
            SuccessChance = 0.7f, InterestChange = 1, TrustChange = 2, CompatibilityChange = 0, Category = DialogueCategory.Premise });
        dialogueOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Qualification].Add(new DialogueOption {
            Text = "I think you're a very thoughtful person, am I right?",
            SuccessChance = 0.6f, InterestChange = 0, TrustChange = 2, CompatibilityChange = 1, Category = DialogueCategory.Qualification });
        dialogueOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Qualification].Add(new DialogueOption {
            Text = "How would your friends describe you?",
            SuccessChance = 0.5f, InterestChange = 0, TrustChange = 1, CompatibilityChange = 2, Category = DialogueCategory.Qualification });
        dialogueOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Narrative].Add(new DialogueOption {
            Text = "Last month, I volunteered at a charity event. It was wonderful.",
            SuccessChance = 0.7f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 0, Category = DialogueCategory.Narrative });
        dialogueOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Narrative].Add(new DialogueOption {
            Text = "Once, I found a lost cat and returned it to its owner.",
            SuccessChance = 0.6f, InterestChange = 0, TrustChange = 2, CompatibilityChange = 0, Category = DialogueCategory.Narrative });
        dialogueOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Sexualization].Add(new DialogueOption {
            Text = "Your eyes are so warm, they make me feel safe.",
            SuccessChance = 0.5f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 0, Category = DialogueCategory.Sexualization });
        dialogueOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Sexualization].Add(new DialogueOption {
            Text = "I feel at peace when I'm with you.",
            SuccessChance = 0.6f, InterestChange = 1, TrustChange = 2, CompatibilityChange = 0, Category = DialogueCategory.Sexualization });
        dialogueOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Close].Add(new DialogueOption {
            Text = "Would you like to meet at a book café together?",
            SuccessChance = 0.8f, InterestChange = 1, TrustChange = 2, CompatibilityChange = 1, Category = DialogueCategory.Close });
        dialogueOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Close].Add(new DialogueOption {
            Text = "It would be nice to see you again tomorrow.",
            SuccessChance = 0.7f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close });

        // CareerWoman
        dialogueOptions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Opening].Clear();
        dialogueOptions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Opening].Add(new DialogueOption { Text = "You look like you run this place.", SuccessChance = 0.7f, InterestChange = 2, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Opening });
        dialogueOptions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Opening].Add(new DialogueOption { Text = "I had to come over and meet the most ambitious person in the room.", SuccessChance = 0.7f, InterestChange = 2, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Opening });
        dialogueOptions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Premise].Clear();
        dialogueOptions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Premise].Add(new DialogueOption { Text = "You and I are not going to get along... or are we?", SuccessChance = 0.7f, InterestChange = 2, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Premise });
        dialogueOptions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Premise].Add(new DialogueOption { Text = "I think you might be the girl my boss warned me about.", SuccessChance = 0.7f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 0, Category = DialogueCategory.Premise });
        dialogueOptions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Qualification].Clear();
        dialogueOptions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Qualification].Add(new DialogueOption { Text = "You're not just about work, are you?", SuccessChance = 0.6f, InterestChange = 1, TrustChange = 2, CompatibilityChange = 0, Category = DialogueCategory.Qualification });
        dialogueOptions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Qualification].Add(new DialogueOption { Text = "If you were me, would you hire you?", SuccessChance = 0.5f, InterestChange = 0, TrustChange = 1, CompatibilityChange = 2, Category = DialogueCategory.Qualification });
        dialogueOptions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Narrative].Clear();
        dialogueOptions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Narrative].Add(new DialogueOption { Text = "Where did you even come from? I wasn't planning on meeting anyone tonight.", SuccessChance = 0.7f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 0, Category = DialogueCategory.Narrative });
        dialogueOptions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Narrative].Add(new DialogueOption { Text = "Please don't fall in love with me... I'm bad news ;)", SuccessChance = 0.5f, InterestChange = 0, TrustChange = 1, CompatibilityChange = 2, Category = DialogueCategory.Narrative });
        dialogueOptions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Sexualization].Add(new DialogueOption {
            Text = "I admire strong and confident people.",
            SuccessChance = 0.5f, InterestChange = 1, TrustChange = 0, CompatibilityChange = 2, Category = DialogueCategory.Sexualization });
        dialogueOptions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Sexualization].Add(new DialogueOption {
            Text = "Exchanging ideas with you is so exciting.",
            SuccessChance = 0.6f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 0, Category = DialogueCategory.Sexualization });
        dialogueOptions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Close].Clear();
        dialogueOptions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Close].Add(new DialogueOption { Text = "It was nice talking to you, what's your number?", SuccessChance = 0.8f, InterestChange = 1, TrustChange = 2, CompatibilityChange = 1, Category = DialogueCategory.Close });
        dialogueOptions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Close].Add(new DialogueOption { Text = "Hmm... so if we wanted to continue this, how would we do that?", SuccessChance = 0.5f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close });

        // ArtisticSoul
        dialogueOptions[CharacterManager.CharacterType.ArtisticSoul][DialogueCategory.Opening].Add(new DialogueOption {
            Text = "Your colorful outfit caught my eye, are you into art?",
            SuccessChance = 0.7f, InterestChange = 2, TrustChange = 0, CompatibilityChange = 1, Category = DialogueCategory.Opening });
        dialogueOptions[CharacterManager.CharacterType.ArtisticSoul][DialogueCategory.Opening].Add(new DialogueOption {
            Text = "How do you see the world with your imagination?",
            SuccessChance = 0.6f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 0, Category = DialogueCategory.Opening });
        dialogueOptions[CharacterManager.CharacterType.ArtisticSoul][DialogueCategory.Premise].Add(new DialogueOption {
            Text = "What's your favorite form of art?",
            SuccessChance = 0.8f, InterestChange = 2, TrustChange = 0, CompatibilityChange = 1, Category = DialogueCategory.Premise });
        dialogueOptions[CharacterManager.CharacterType.ArtisticSoul][DialogueCategory.Premise].Add(new DialogueOption {
            Text = "How do you feel when you look at a painting?",
            SuccessChance = 0.7f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 0, Category = DialogueCategory.Premise });
        dialogueOptions[CharacterManager.CharacterType.ArtisticSoul][DialogueCategory.Qualification].Add(new DialogueOption {
            Text = "I think you're very creative, am I right?",
            SuccessChance = 0.6f, InterestChange = 1, TrustChange = 2, CompatibilityChange = 0, Category = DialogueCategory.Qualification });
        dialogueOptions[CharacterManager.CharacterType.ArtisticSoul][DialogueCategory.Qualification].Add(new DialogueOption {
            Text = "What inspires your imagination the most?",
            SuccessChance = 0.5f, InterestChange = 0, TrustChange = 1, CompatibilityChange = 2, Category = DialogueCategory.Qualification });
        dialogueOptions[CharacterManager.CharacterType.ArtisticSoul][DialogueCategory.Narrative].Add(new DialogueOption {
            Text = "Last month, I exhibited my own painting at a gallery.",
            SuccessChance = 0.7f, InterestChange = 1, TrustChange = 0, CompatibilityChange = 2, Category = DialogueCategory.Narrative });
        dialogueOptions[CharacterManager.CharacterType.ArtisticSoul][DialogueCategory.Narrative].Add(new DialogueOption {
            Text = "Once, I read my poem in front of a crowd.",
            SuccessChance = 0.6f, InterestChange = 0, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Narrative });
        dialogueOptions[CharacterManager.CharacterType.ArtisticSoul][DialogueCategory.Sexualization].Add(new DialogueOption {
            Text = "Your gaze is as impressive as your art.",
            SuccessChance = 0.5f, InterestChange = 1, TrustChange = 0, CompatibilityChange = 2, Category = DialogueCategory.Sexualization });
        dialogueOptions[CharacterManager.CharacterType.ArtisticSoul][DialogueCategory.Sexualization].Add(new DialogueOption {
            Text = "I'd love to paint with you someday.",
            SuccessChance = 0.6f, InterestChange = 2, TrustChange = 0, CompatibilityChange = 1, Category = DialogueCategory.Sexualization });
        dialogueOptions[CharacterManager.CharacterType.ArtisticSoul][DialogueCategory.Close].Add(new DialogueOption {
            Text = "Would you like to visit an art gallery together?",
            SuccessChance = 0.8f, InterestChange = 1, TrustChange = 2, CompatibilityChange = 1, Category = DialogueCategory.Close });
        dialogueOptions[CharacterManager.CharacterType.ArtisticSoul][DialogueCategory.Close].Add(new DialogueOption {
            Text = "Shall we draw something together?",
            SuccessChance = 0.7f, InterestChange = 2, TrustChange = 1, CompatibilityChange = 0, Category = DialogueCategory.Close });

        // Athletic
        dialogueOptions[CharacterManager.CharacterType.Athletic][DialogueCategory.Opening].Add(new DialogueOption {
            Text = "It looks like it'll be hard to beat you at the gym.",
            SuccessChance = 0.7f, InterestChange = 2, TrustChange = 0, CompatibilityChange = 1, Category = DialogueCategory.Opening });
        dialogueOptions[CharacterManager.CharacterType.Athletic][DialogueCategory.Opening].Add(new DialogueOption {
            Text = "Your energy is really motivating!",
            SuccessChance = 0.6f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 0, Category = DialogueCategory.Opening });
        dialogueOptions[CharacterManager.CharacterType.Athletic][DialogueCategory.Premise].Add(new DialogueOption {
            Text = "What's your favorite sport?",
            SuccessChance = 0.8f, InterestChange = 2, TrustChange = 0, CompatibilityChange = 1, Category = DialogueCategory.Premise });
        dialogueOptions[CharacterManager.CharacterType.Athletic][DialogueCategory.Premise].Add(new DialogueOption {
            Text = "Have you ever come first in a competition?",
            SuccessChance = 0.7f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 0, Category = DialogueCategory.Premise });
        dialogueOptions[CharacterManager.CharacterType.Athletic][DialogueCategory.Qualification].Add(new DialogueOption {
            Text = "I think you're very disciplined, am I right?",
            SuccessChance = 0.6f, InterestChange = 1, TrustChange = 2, CompatibilityChange = 0, Category = DialogueCategory.Qualification });
        dialogueOptions[CharacterManager.CharacterType.Athletic][DialogueCategory.Qualification].Add(new DialogueOption {
            Text = "How are you at teamwork?",
            SuccessChance = 0.5f, InterestChange = 0, TrustChange = 1, CompatibilityChange = 2, Category = DialogueCategory.Qualification });
        dialogueOptions[CharacterManager.CharacterType.Athletic][DialogueCategory.Narrative].Add(new DialogueOption {
            Text = "Last week, I ran a marathon.",
            SuccessChance = 0.7f, InterestChange = 1, TrustChange = 0, CompatibilityChange = 2, Category = DialogueCategory.Narrative });
        dialogueOptions[CharacterManager.CharacterType.Athletic][DialogueCategory.Narrative].Add(new DialogueOption {
            Text = "Once, I led my team to a championship.",
            SuccessChance = 0.6f, InterestChange = 0, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Narrative });
        dialogueOptions[CharacterManager.CharacterType.Athletic][DialogueCategory.Sexualization].Add(new DialogueOption {
            Text = "Your physique is really impressive.",
            SuccessChance = 0.5f, InterestChange = 1, TrustChange = 0, CompatibilityChange = 2, Category = DialogueCategory.Sexualization });
        dialogueOptions[CharacterManager.CharacterType.Athletic][DialogueCategory.Sexualization].Add(new DialogueOption {
            Text = "I'd love to work out with you someday.",
            SuccessChance = 0.6f, InterestChange = 2, TrustChange = 0, CompatibilityChange = 1, Category = DialogueCategory.Sexualization });
        dialogueOptions[CharacterManager.CharacterType.Athletic][DialogueCategory.Close].Add(new DialogueOption {
            Text = "Would you like to go for a run together?",
            SuccessChance = 0.8f, InterestChange = 1, TrustChange = 2, CompatibilityChange = 1, Category = DialogueCategory.Close });
        dialogueOptions[CharacterManager.CharacterType.Athletic][DialogueCategory.Close].Add(new DialogueOption {
            Text = "Shall we have a healthy smoothie together?",
            SuccessChance = 0.7f, InterestChange = 2, TrustChange = 1, CompatibilityChange = 0, Category = DialogueCategory.Close });

        // Karakter soruları/cevapları ve follow-up seçenekleri ekle
        characterQuestions.Clear();
        followUpOptions.Clear();
        foreach (CharacterManager.CharacterType type in System.Enum.GetValues(typeof(CharacterManager.CharacterType)))
        {
            characterQuestions[type] = new Dictionary<DialogueCategory, List<string>>();
            followUpOptions[type] = new Dictionary<DialogueCategory, List<List<DialogueOption>>>();
            foreach (DialogueCategory category in System.Enum.GetValues(typeof(DialogueCategory)))
            {
                characterQuestions[type][category] = new List<string>();
                followUpOptions[type][category] = new List<List<DialogueOption>>();
            }
        }
        // Good Girl - Opening
        characterQuestions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Opening].AddRange(new List<string> {
            "I'm preparing for my biology exam. What about you, do you like science or arts more?",
            "Do you always study in cafes?",
            "What's your favorite subject?"
        });
        followUpOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Opening].Add(new List<DialogueOption> {
            new DialogueOption { Text = "I love science, especially biology.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Opening },
            new DialogueOption { Text = "I never liked school.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Opening }
        });
        followUpOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Opening].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Only when I need a change of scenery.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Opening },
            new DialogueOption { Text = "No, I just like the coffee.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Opening }
        });
        followUpOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Opening].Add(new List<DialogueOption> {
            new DialogueOption { Text = "English was always my favorite.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Opening },
            new DialogueOption { Text = "I never paid attention in class.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Opening }
        });
        // ... diğer karakterler ve kategoriler için de benzer şekilde eklenebilir ...

        // Artistic Soul - Opening
        characterQuestions[CharacterManager.CharacterType.ArtisticSoul][DialogueCategory.Opening].AddRange(new List<string> {
            "What inspires you the most in life?",
            "Do you create art, or just appreciate it?",
            "If you could paint any moment, what would it be?"
        });
        followUpOptions[CharacterManager.CharacterType.ArtisticSoul][DialogueCategory.Opening].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Nature always inspires me.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Opening },
            new DialogueOption { Text = "I don't really get inspired much.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Opening }
        });
        followUpOptions[CharacterManager.CharacterType.ArtisticSoul][DialogueCategory.Opening].Add(new List<DialogueOption> {
            new DialogueOption { Text = "I love to draw and paint in my free time.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Opening },
            new DialogueOption { Text = "I'm not really into art.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Opening }
        });
        followUpOptions[CharacterManager.CharacterType.ArtisticSoul][DialogueCategory.Opening].Add(new List<DialogueOption> {
            new DialogueOption { Text = "I'd paint this moment right now.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Opening },
            new DialogueOption { Text = "Probably just a blank canvas.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Opening }
        });
        // Career Woman - Opening
        characterQuestions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Opening].AddRange(new List<string> {
            "What drives you to succeed?",
            "Do you believe in work-life balance?",
            "What's your biggest ambition?"
        });
        followUpOptions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Opening].Add(new List<DialogueOption> {
            new DialogueOption { Text = "I love a good challenge.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Opening },
            new DialogueOption { Text = "I just do what I have to.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Opening }
        });
        followUpOptions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Opening].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Balance is key to happiness.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Opening },
            new DialogueOption { Text = "I think work is everything.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Opening }
        });
        followUpOptions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Opening].Add(new List<DialogueOption> {
            new DialogueOption { Text = "I want to make a difference in the world.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Opening },
            new DialogueOption { Text = "I just want to get rich.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Opening }
        });
        // Athletic - Opening
        characterQuestions[CharacterManager.CharacterType.Athletic][DialogueCategory.Opening].AddRange(new List<string> {
            "What's your favorite way to stay active?",
            "Do you play any sports?",
            "How do you stay motivated?"
        });
        followUpOptions[CharacterManager.CharacterType.Athletic][DialogueCategory.Opening].Add(new List<DialogueOption> {
            new DialogueOption { Text = "I love running and hiking.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Opening },
            new DialogueOption { Text = "I prefer watching TV.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Opening }
        });
        followUpOptions[CharacterManager.CharacterType.Athletic][DialogueCategory.Opening].Add(new List<DialogueOption> {
            new DialogueOption { Text = "I play basketball on weekends.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Opening },
            new DialogueOption { Text = "I'm not really into sports.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Opening }
        });
        followUpOptions[CharacterManager.CharacterType.Athletic][DialogueCategory.Opening].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Setting goals keeps me going.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Opening },
            new DialogueOption { Text = "I just go with the flow.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Opening }
        });
        // Mysterious Girl - Opening (English only)
        characterQuestions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Opening].Clear();
        characterQuestions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Opening].AddRange(new List<string> {
            "What brings you to a night like this, I wonder?",
            "Do you believe in fate?",
            "What's the most mysterious thing about you?"
        });
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Opening].Clear();
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Opening].Add(new List<DialogueOption> {
            new DialogueOption { Text = "I just liked the atmosphere.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Opening },
            new DialogueOption { Text = "I got lost here.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Opening }
        });
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Opening].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Sometimes, yes. Some meetings feel meant to be.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Opening },
            new DialogueOption { Text = "Not really, I think everything is random.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Opening }
        });
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Opening].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Maybe you'll find out if we talk more.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Opening },
            new DialogueOption { Text = "I'm not that interesting, honestly.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Opening }
        });
        // Mysterious Girl - Premise (English only)
        characterQuestions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Premise].Clear();
        characterQuestions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Premise].AddRange(new List<string> {
            "Do you think everyone has a secret?",
            "What's the most mysterious place you've visited?",
            "Do you trust people easily?"
        });
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Premise].Clear();
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Premise].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Yes, everyone hides something.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Premise },
            new DialogueOption { Text = "No, most people are open books.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Premise }
        });
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Premise].Add(new List<DialogueOption> {
            new DialogueOption { Text = "A hidden garden in the city.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Premise },
            new DialogueOption { Text = "I don't really travel much.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Premise }
        });
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Premise].Add(new List<DialogueOption> {
            new DialogueOption { Text = "I trust, but I'm careful.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Premise },
            new DialogueOption { Text = "I never trust anyone.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Premise }
        });
        // Mysterious Girl - Narrative (English only)
        characterQuestions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Narrative].Clear();
        characterQuestions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Narrative].AddRange(new List<string> {
            "What was the most mysterious moment in your life?",
            "Have you ever kept a secret from someone close to you?",
            "Do you enjoy solving mysteries or puzzles?"
        });
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Narrative].Clear();
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Narrative].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Once, I found a hidden garden.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Narrative },
            new DialogueOption { Text = "Nothing mysterious ever happened to me.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Narrative }
        });
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Narrative].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Yes, but it was for a good reason.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Narrative },
            new DialogueOption { Text = "No, I always tell the truth.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Narrative }
        });
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Narrative].Add(new List<DialogueOption> {
            new DialogueOption { Text = "I love solving mysteries, it's exciting!", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Narrative },
            new DialogueOption { Text = "Not really, I get bored easily.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Narrative }
        });
        // Mysterious Girl - Intimacy (English only)
        characterQuestions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Intimacy].Clear();
        characterQuestions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Intimacy].AddRange(new List<string> {
            "What does intimacy mean to you?",
            "Do you find it easy to open up to someone?",
            "What's the most romantic thing you've ever done?"
        });
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Intimacy].Clear();
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Intimacy].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Only if I feel a real connection.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Intimacy },
            new DialogueOption { Text = "No, I never open up.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Intimacy }
        });
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Intimacy].Add(new List<DialogueOption> {
            new DialogueOption { Text = "It's about being truly yourself with someone.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Intimacy },
            new DialogueOption { Text = "It's just physical.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Intimacy }
        });
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Intimacy].Add(new List<DialogueOption> {
            new DialogueOption { Text = "I once wrote a poem for someone I loved.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Intimacy },
            new DialogueOption { Text = "I don't do romantic things.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Intimacy }
        });
        // Mysterious Girl - Close (English only)
        characterQuestions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Close].Clear();
        characterQuestions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Close].AddRange(new List<string> {
            "How would you like this night to end?",
            "Would you trust me to walk you home?",
            "Do you believe in serendipity?"
        });
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Close].Clear();
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Close].Add(new List<DialogueOption> {
            new DialogueOption { Text = "With a walk together.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close },
            new DialogueOption { Text = "I just want to go home right away.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Close }
        });
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Close].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Yes, I trust you.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close },
            new DialogueOption { Text = "No, I prefer to go alone.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Close }
        });
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Close].Add(new List<DialogueOption> {
            new DialogueOption { Text = "I do, sometimes the universe surprises us.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close },
            new DialogueOption { Text = "Not really, I think everything is coincidence.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Close }
        });
        // MysteriousGirl - Follow-up responses (English only)
        followUpResponses[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Opening].Clear();
        followUpResponses[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Opening].Add(new List<string> {
            "Sometimes the best nights are unplanned.",
            "Well, at least you found me!"
        });
        followUpResponses[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Opening].Add(new List<string> {
            "I like to think so too.",
            "Maybe randomness is more fun."
        });
        followUpResponses[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Opening].Add(new List<string> {
            "Maybe I will... if you keep me interested.",
            "I doubt that!"
        });
        followUpResponses[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Premise].Clear();
        followUpResponses[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Premise].Add(new List<string> {
            "Everyone has a shadow side.",
            "Some people are easier to read than others."
        });
        followUpResponses[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Premise].Add(new List<string> {
            "That place felt magical.",
            "Maybe you should travel more."
        });
        followUpResponses[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Premise].Add(new List<string> {
            "Caution is wise.",
            "Trust is a rare thing."
        });
        followUpResponses[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Narrative].Clear();
        followUpResponses[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Narrative].Add(new List<string> {
            "That sounds enchanting.",
            "Maybe your story is just beginning."
        });
        followUpResponses[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Narrative].Add(new List<string> {
            "Sometimes secrets protect us.",
            "Honesty is brave."
        });
        followUpResponses[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Narrative].Add(new List<string> {
            "I love a good mystery too!",
            "Maybe you just haven't found the right puzzle."
        });
        followUpResponses[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Intimacy].Clear();
        followUpResponses[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Intimacy].Add(new List<string> {
            "That's honest. I appreciate that.",
            "I see, that's a bit sad."
        });
        followUpResponses[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Intimacy].Add(new List<string> {
            "That's a beautiful way to see it.",
            "I think it's more than that."
        });
        followUpResponses[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Intimacy].Add(new List<string> {
            "That's really romantic!",
            "Maybe you just haven't found the right person yet."
        });
        followUpResponses[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Close].Clear();
        followUpResponses[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Close].Add(new List<string> {
            "A walk sounds perfect for a mysterious night.",
            "Maybe next time, then."
        });
        followUpResponses[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Close].Add(new List<string> {
            "That means a lot. Thank you for trusting me.",
            "I respect your independence."
        });
        followUpResponses[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Close].Add(new List<string> {
            "I like to believe in little miracles.",
            "Maybe, or maybe we make our own fate."
        });

        // Wild Girl - Premise
        characterQuestions[CharacterManager.CharacterType.WildType][DialogueCategory.Premise].AddRange(new List<string> {
            "What's the craziest thing you've done for fun?",
            "Do you like breaking the rules?",
            "What's your idea of a perfect night out?"
        });

        characterQuestions[CharacterManager.CharacterType.ArtisticSoul][DialogueCategory.Narrative].AddRange(new List<string> {
            "What's the most emotional piece of art you've seen?",
            "Do you ever get lost in your imagination?",
            "Have you ever shared your art with someone special?"
        });
        followUpOptions[CharacterManager.CharacterType.ArtisticSoul][DialogueCategory.Narrative].Add(new List<DialogueOption> {
            new DialogueOption { Text = "A painting that made me cry.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Narrative },
            new DialogueOption { Text = "I don't really look at art.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Narrative }
        });
        // ... ve diğer sorular için de aynı şekilde ...

        // Career Woman - Narrative
        characterQuestions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Narrative].AddRange(new List<string> {
            "What's the biggest risk you've taken at work?",
            "Do you ever feel like giving up?",
            "Who inspires you professionally?"
        });
        followUpOptions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Narrative].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Starting my own project.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Narrative },
            new DialogueOption { Text = "I avoid risks.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Narrative }
        });
        // ... diğer sorular ve seçenekler aynı şekilde ...

        // Athletic - Narrative
        characterQuestions[CharacterManager.CharacterType.Athletic][DialogueCategory.Narrative].AddRange(new List<string> {
            "What's your favorite sports memory?",
            "Do you ever get nervous before a match?",
            "Who do you look up to in sports?"
        });
        followUpOptions[CharacterManager.CharacterType.Athletic][DialogueCategory.Narrative].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Winning my first game.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Narrative },
            new DialogueOption { Text = "I don't have any.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Narrative }
        });
        followUpOptions[CharacterManager.CharacterType.Athletic][DialogueCategory.Narrative].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Yes, but it motivates me.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Narrative },
            new DialogueOption { Text = "No, I don't care much.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Narrative }
        });
        followUpOptions[CharacterManager.CharacterType.Athletic][DialogueCategory.Narrative].Add(new List<DialogueOption> {
            new DialogueOption { Text = "My coach, they're amazing.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Narrative },
            new DialogueOption { Text = "No one, really.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Narrative }
        });
        // Athletic - Intimacy
        characterQuestions[CharacterManager.CharacterType.Athletic][DialogueCategory.Intimacy].AddRange(new List<string> {
            "Is working out together romantic?",
            "Would you go on a fitness date?",
            "What's your idea of a perfect active day?"
        });
        followUpOptions[CharacterManager.CharacterType.Athletic][DialogueCategory.Intimacy].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Definitely, it's fun and bonding.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Intimacy },
            new DialogueOption { Text = "No, it's just exercise.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Intimacy }
        });
        followUpOptions[CharacterManager.CharacterType.Athletic][DialogueCategory.Intimacy].Add(new List<DialogueOption> {
            new DialogueOption { Text = "That sounds perfect!", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Intimacy },
            new DialogueOption { Text = "I'd rather not.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Intimacy }
        });
        followUpOptions[CharacterManager.CharacterType.Athletic][DialogueCategory.Intimacy].Add(new List<DialogueOption> {
            new DialogueOption { Text = "A hike with someone special.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Intimacy },
            new DialogueOption { Text = "Staying home alone.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Intimacy }
        });
        // Athletic - Close
        characterQuestions[CharacterManager.CharacterType.Athletic][DialogueCategory.Close].AddRange(new List<string> {
            "Want to go for a run together?",
            "Can I join your next workout?",
            "Would you like to try a new sport with me?"
        });
        followUpOptions[CharacterManager.CharacterType.Athletic][DialogueCategory.Close].Add(new List<DialogueOption> {
            new DialogueOption { Text = "I'd love to!", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close },
            new DialogueOption { Text = "Running isn't my thing.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Close }
        });
        followUpOptions[CharacterManager.CharacterType.Athletic][DialogueCategory.Close].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Of course, let's do it!", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close },
            new DialogueOption { Text = "I prefer to train alone.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Close }
        });
        followUpOptions[CharacterManager.CharacterType.Athletic][DialogueCategory.Close].Add(new List<DialogueOption> {
            new DialogueOption { Text = "That sounds fun!", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close },
            new DialogueOption { Text = "I'm not adventurous.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Close }
        });
        // ... (benzer şekilde MysteriousGirl, WildType, GoodGirl için de ekle) ...

        // --- TÜM KARAKTERLER VE KATEGORİLER İÇİN EKSİK SORU/CEVAP EKLEME ---
        foreach (CharacterManager.CharacterType type in System.Enum.GetValues(typeof(CharacterManager.CharacterType)))
        {
            foreach (DialogueCategory category in System.Enum.GetValues(typeof(DialogueCategory)))
            {
                // Eğer o karakter ve kategori için hiç soru yoksa örnek bir soru ekle
                if (characterQuestions[type][category].Count == 0)
                {
                    characterQuestions[type][category].Add($"({type}) {category} için örnek bir soru nedir?");
                }
                // Eğer o karakter ve kategori için hiç follow-up yoksa örnek iki cevap ekle
                if (followUpOptions[type][category].Count == 0)
                {
                    followUpOptions[type][category].Add(new List<DialogueOption> {
                        new DialogueOption { Text = $"({type}) {category} için olumlu cevap", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = category },
                        new DialogueOption { Text = $"({type}) {category} için olumsuz cevap", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = category }
                    });
                }
            }
        }

        // Wild Girl - Narrative
        characterQuestions[CharacterManager.CharacterType.WildType][DialogueCategory.Narrative].Clear();
        characterQuestions[CharacterManager.CharacterType.WildType][DialogueCategory.Narrative].AddRange(new List<string> {
            "What was your wildest night like?",
            "Have you ever gone on a spontaneous adventure?",
            "What is the moment you are most proud of in your life?"
        });
        followUpOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Narrative].Clear();
        followUpOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Narrative].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Once, I danced until sunrise!", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Narrative },
            new DialogueOption { Text = "Wild nights are not for me.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Narrative }
        });
        followUpOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Narrative].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Yes, spontaneous adventures are my favorite!", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Narrative },
            new DialogueOption { Text = "I always act according to a plan.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Narrative }
        });
        followUpOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Narrative].Add(new List<DialogueOption> {
            new DialogueOption { Text = "The moment I helped a friend out of trouble.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Narrative },
            new DialogueOption { Text = "I haven't had such a moment yet.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Narrative }
        });
        // Wild Girl - Intimacy
        characterQuestions[CharacterManager.CharacterType.WildType][DialogueCategory.Intimacy].Clear();
        characterQuestions[CharacterManager.CharacterType.WildType][DialogueCategory.Intimacy].AddRange(new List<string> {
            "What does intimacy mean to you?",
            "Do you open up to someone easily?",
            "What was your most romantic moment?"
        });
        followUpOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Intimacy].Clear();
        followUpOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Intimacy].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Intimacy means being able to be myself freely.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Intimacy },
            new DialogueOption { Text = "Intimacy is not for me.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Intimacy }
        });
        followUpOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Intimacy].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Sometimes, if it's the right person.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Intimacy },
            new DialogueOption { Text = "No, I have my walls.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Intimacy }
        });
        followUpOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Intimacy].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Walking hand in hand at sunset.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Intimacy },
            new DialogueOption { Text = "Romance is not for me.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Intimacy }
        });
        // Wild Girl - Close
        characterQuestions[CharacterManager.CharacterType.WildType][DialogueCategory.Close].Clear();
        characterQuestions[CharacterManager.CharacterType.WildType][DialogueCategory.Close].AddRange(new List<string> {
            "Would you like to see me again?",
            "Shall we go on a new adventure together?",
            "How do you think this night should end?"
        });
        followUpOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Close].Clear();
        followUpOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Close].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Absolutely, I had a great time!", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close },
            new DialogueOption { Text = "I don't think so, this is enough for me.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Close }
        });
        followUpOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Close].Add(new List<DialogueOption> {
            new DialogueOption { Text = "I'm always up for new adventures!", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close },
            new DialogueOption { Text = "I want to go home.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Close }
        });
        followUpOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Close].Add(new List<DialogueOption> {
            new DialogueOption { Text = "It should end with a nice walk.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close },
            new DialogueOption { Text = "I should go home right away.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Close }
        });

        // Mysterious Girl - Kısa ve akıcı diyalog akışı
        characterQuestions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Opening].Clear();
        characterQuestions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Opening].Add("Böyle bir geceye seni ne getirdi, merak ettim.");
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Opening].Clear();
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Opening].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Sadece atmosferi sevdim.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Opening },
            new DialogueOption { Text = "Burada kayboldum.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Opening }
        });

        characterQuestions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Premise].Clear();
        characterQuestions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Premise].Add("Sence herkesin bir sırrı var mıdır?");
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Premise].Clear();
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Premise].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Evet, herkes bir şeyler saklar.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Premise },
            new DialogueOption { Text = "Hayır, çoğu insan açık kitaptır.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Premise }
        });

        characterQuestions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Narrative].Clear();
        characterQuestions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Narrative].Add("Hayatında en gizemli an neydi?");
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Narrative].Clear();
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Narrative].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Bir keresinde gizli bir bahçe bulmuştum.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Narrative },
            new DialogueOption { Text = "Hayatımda gizemli bir şey olmadı.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Narrative }
        });

        characterQuestions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Close].Clear();
        characterQuestions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Close].Add("Bu geceyi nasıl bitirmek isterdin?");
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Close].Clear();
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Close].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Birlikte yürüyüş yaparak.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close },
            new DialogueOption { Text = "Hemen eve gitmek istiyorum.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Close }
        });

        // Mysterious Girl - Short and fluent dialogue flow (English only)
        characterQuestions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Opening].Clear();
        characterQuestions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Opening].Add("What brings you to a night like this, I wonder?");
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Opening].Clear();
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Opening].Add(new List<DialogueOption> {
            new DialogueOption { Text = "I just liked the atmosphere.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Opening },
            new DialogueOption { Text = "I got lost here.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Opening }
        });

        characterQuestions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Premise].Clear();
        characterQuestions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Premise].Add("Do you think everyone has a secret?");
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Premise].Clear();
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Premise].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Yes, everyone hides something.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Premise },
            new DialogueOption { Text = "No, most people are open books.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Premise }
        });

        characterQuestions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Narrative].Clear();
        characterQuestions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Narrative].Add("What was the most mysterious moment in your life?");
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Narrative].Clear();
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Narrative].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Once, I found a hidden garden.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Narrative },
            new DialogueOption { Text = "Nothing mysterious ever happened to me.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Narrative }
        });

        characterQuestions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Close].Clear();
        characterQuestions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Close].Add("How would you like this night to end?");
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Close].Clear();
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Close].Add(new List<DialogueOption> {
            new DialogueOption { Text = "With a walk together.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close },
            new DialogueOption { Text = "I just want to go home right away.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Close }
        });

        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Intimacy].Clear();
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Intimacy].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Only if I feel a real connection.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Intimacy },
            new DialogueOption { Text = "No, I never open up.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Intimacy }
        });
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Intimacy].Add(new List<DialogueOption> {
            new DialogueOption { Text = "It's about being truly yourself with someone.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Intimacy },
            new DialogueOption { Text = "It's just physical.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Intimacy }
        });
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Intimacy].Add(new List<DialogueOption> {
            new DialogueOption { Text = "I once wrote a poem for someone I loved.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Intimacy },
            new DialogueOption { Text = "I don't do romantic things.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Intimacy }
        });

        // followUpResponses için de başlatma
        followUpResponses.Clear();
        foreach (CharacterManager.CharacterType type in System.Enum.GetValues(typeof(CharacterManager.CharacterType)))
        {
            followUpResponses[type] = new Dictionary<DialogueCategory, List<List<string>>>();
            foreach (DialogueCategory category in System.Enum.GetValues(typeof(DialogueCategory)))
            {
                followUpResponses[type][category] = new List<List<string>>();
            }
        }
        // MysteriousGirl Intimacy responses
        followUpResponses[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Intimacy].Clear();
        followUpResponses[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Intimacy].Add(new List<string> {
            "That's honest. I appreciate that.",
            "I see, that's a bit sad."
        });
        followUpResponses[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Intimacy].Add(new List<string> {
            "That's a beautiful way to see it.",
            "I think it's more than that."
        });
        followUpResponses[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Intimacy].Add(new List<string> {
            "That's really romantic!",
            "Maybe you just haven't found the right person yet."
        });
        // ... diğer karakterler ve bölümler için de benzer şekilde eklenebilir ...

        // GoodGirl Opening responses
        followUpResponses[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Opening].Clear();
        followUpResponses[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Opening].Add(new List<string> {
            "That's great! Science is fascinating, isn't it?",
            "Oh, that's a shame. School can be fun sometimes!"
        });
        followUpResponses[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Opening].Add(new List<string> {
            "Me too! A change of scenery helps me focus.",
            "Haha, I guess the coffee is good here!"
        });
        followUpResponses[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Opening].Add(new List<string> {
            "English is a wonderful subject. I love reading.",
            "You must have had more fun outside the classroom!"
        });

        // GoodGirl Premise questions, options, and responses
        characterQuestions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Premise].Clear();
        characterQuestions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Premise].AddRange(new List<string> {
            "What's your favorite childhood memory?",
            "What do you value most in life?",
            "Do you believe in true friendship?"
        });
        followUpOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Premise].Clear();
        followUpOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Premise].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Spending time with my family during holidays.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Premise },
            new DialogueOption { Text = "I don't really remember my childhood.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Premise }
        });
        followUpOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Premise].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Kindness and honesty are most important to me.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Premise },
            new DialogueOption { Text = "Money and success, of course.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Premise }
        });
        followUpOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Premise].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Absolutely, I think true friends are rare and precious.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Premise },
            new DialogueOption { Text = "Not really, people always disappoint me.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Premise }
        });
        followUpResponses[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Premise].Clear();
        followUpResponses[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Premise].Add(new List<string> {
            "That sounds so lovely! Family is everything.",
            "Oh, that's a bit sad. I hope you make new happy memories."
        });
        followUpResponses[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Premise].Add(new List<string> {
            "I totally agree! Kindness makes the world better.",
            "Hmm, I think there's more to life than that."
        });
        followUpResponses[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Premise].Add(new List<string> {
            "True friends are the best part of life.",
            "I hope you find someone you can trust."
        });

        // Good Girl - Narrative
        characterQuestions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Narrative].Clear();
        characterQuestions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Narrative].AddRange(new List<string> {
            "Have you ever helped someone in need?",
            "What's the kindest thing someone has done for you?",
            "Do you believe small acts can change the world?"
        });
        followUpOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Narrative].Clear();
        followUpOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Narrative].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Yes, I once volunteered at a shelter.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Narrative },
            new DialogueOption { Text = "Not really, I usually focus on myself.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Narrative }
        });
        followUpOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Narrative].Add(new List<DialogueOption> {
            new DialogueOption { Text = "A friend supported me when I was down.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Narrative },
            new DialogueOption { Text = "I can't remember anything like that.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Narrative }
        });
        followUpOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Narrative].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Absolutely! Even a smile can make a difference.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Narrative },
            new DialogueOption { Text = "I don't think small things matter much.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Narrative }
        });
        followUpResponses[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Narrative].Clear();
        followUpResponses[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Narrative].Add(new List<string> {
            "That's wonderful! The world needs more kindness.",
            "Maybe you just haven't had the chance yet."
        });
        followUpResponses[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Narrative].Add(new List<string> {
            "True friends are a real treasure.",
            "I hope you experience kindness someday."
        });
        followUpResponses[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Narrative].Add(new List<string> {
            "I believe that too! Small things matter.",
            "Sometimes the little things are bigger than we think."
        });

        // Good Girl - Intimacy
        characterQuestions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Intimacy].Clear();
        characterQuestions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Intimacy].AddRange(new List<string> {
            "What does intimacy mean to you?",
            "Do you find it easy to open up to someone you care about?",
            "What's the most romantic thing you've ever done?"
        });
        followUpOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Intimacy].Clear();
        followUpOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Intimacy].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Intimacy is about trust and feeling safe.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Intimacy },
            new DialogueOption { Text = "I don't really think about intimacy much.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Intimacy }
        });
        followUpOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Intimacy].Add(new List<DialogueOption> {
            new DialogueOption { Text = "If I trust someone, yes, I can open up.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Intimacy },
            new DialogueOption { Text = "No, I usually keep my feelings to myself.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Intimacy }
        });
        followUpOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Intimacy].Add(new List<DialogueOption> {
            new DialogueOption { Text = "I once wrote a heartfelt letter to someone I loved.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Intimacy },
            new DialogueOption { Text = "I'm not really the romantic type.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Intimacy }
        });
        followUpResponses[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Intimacy].Clear();
        followUpResponses[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Intimacy].Add(new List<string> {
            "That's so true. Feeling safe is everything.",
            "Maybe you'll discover it one day."
        });
        followUpResponses[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Intimacy].Add(new List<string> {
            "Trust makes all the difference.",
            "Sometimes it's hard, but that's okay."
        });
        followUpResponses[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Intimacy].Add(new List<string> {
            "That's really sweet! Letters are so personal.",
            "That's okay, everyone shows love differently."
        });

        // Good Girl - Close
        characterQuestions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Close].Clear();
        characterQuestions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Close].AddRange(new List<string> {
            "Would you like me to walk you home?",
            "How would you feel about spending the rest of the evening together?",
            "Is it too soon to invite you over for tea?"
        });
        followUpOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Close].Clear();
        followUpOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Close].Add(new List<DialogueOption> {
            new DialogueOption { Text = "That would be lovely, thank you!", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close },
            new DialogueOption { Text = "No, I can go alone.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Close }
        });
        followUpOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Close].Add(new List<DialogueOption> {
            new DialogueOption { Text = "I'd enjoy that, as long as we keep it sweet.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close },
            new DialogueOption { Text = "I think it's better if we say goodnight here.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Close }
        });
        followUpOptions[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Close].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Tea sounds nice, but only if you promise to behave!", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close },
            new DialogueOption { Text = "Maybe another time, it's a bit soon.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Close }
        });
        followUpResponses[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Close].Clear();
        followUpResponses[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Close].Add(new List<string> {
            "You're such a gentleman.",
            "Alright, maybe next time."
        });
        followUpResponses[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Close].Add(new List<string> {
            "I like that, let's take it slow.",
            "I understand, thank you for tonight."
        });
        followUpResponses[CharacterManager.CharacterType.GoodGirl][DialogueCategory.Close].Add(new List<string> {
            "Deal! But just tea, okay?",
            "No worries, I appreciate your honesty."
        });

        // Mysterious Girl - Close (Going home theme)
        characterQuestions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Close].Clear();
        characterQuestions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Close].AddRange(new List<string> {
            "Would you trust me to walk you home tonight?",
            "How would you feel about ending the night together at my place?",
            "Do you believe some nights are meant to end with a little mystery?"
        });
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Close].Clear();
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Close].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Yes, I trust you. Lead the way.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close },
            new DialogueOption { Text = "I'd rather go alone tonight.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Close }
        });
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Close].Add(new List<DialogueOption> {
            new DialogueOption { Text = "I'd like that, as long as you keep it mysterious.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close },
            new DialogueOption { Text = "Maybe another time, it's a bit soon.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Close }
        });
        followUpOptions[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Close].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Absolutely, let's make this night unforgettable.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close },
            new DialogueOption { Text = "I think it's better to say goodnight here.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Close }
        });
        followUpResponses[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Close].Clear();
        followUpResponses[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Close].Add(new List<string> {
            "Trust is rare. Let's see where the night takes us.",
            "I respect your boundaries."
        });
        followUpResponses[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Close].Add(new List<string> {
            "Mystery is my favorite companion.",
            "Patience is a virtue."
        });
        followUpResponses[CharacterManager.CharacterType.MysteriousGirl][DialogueCategory.Close].Add(new List<string> {
            "I like your sense of adventure.",
            "Sometimes, the best stories end quietly."
        });

        // Athletic Girl - Close (Going home theme)
        characterQuestions[CharacterManager.CharacterType.Athletic][DialogueCategory.Close].Clear();
        characterQuestions[CharacterManager.CharacterType.Athletic][DialogueCategory.Close].AddRange(new List<string> {
            "Would you like to come over for a post-workout smoothie at my place?",
            "How about we end the night with a walk home together?",
            "Do you think a perfect day should end with good company at home?"
        });
        followUpOptions[CharacterManager.CharacterType.Athletic][DialogueCategory.Close].Clear();
        followUpOptions[CharacterManager.CharacterType.Athletic][DialogueCategory.Close].Add(new List<DialogueOption> {
            new DialogueOption { Text = "That sounds great! I love smoothies.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close },
            new DialogueOption { Text = "Maybe next time, I'm tired tonight.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Close }
        });
        followUpOptions[CharacterManager.CharacterType.Athletic][DialogueCategory.Close].Add(new List<DialogueOption> {
            new DialogueOption { Text = "I'd love to walk home with you.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close },
            new DialogueOption { Text = "I think I'll go alone tonight.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Close }
        });
        followUpOptions[CharacterManager.CharacterType.Athletic][DialogueCategory.Close].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Definitely, good company makes everything better.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close },
            new DialogueOption { Text = "Sometimes I just want to crash alone.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Close }
        });
        followUpResponses[CharacterManager.CharacterType.Athletic][DialogueCategory.Close].Clear();
        followUpResponses[CharacterManager.CharacterType.Athletic][DialogueCategory.Close].Add(new List<string> {
            "Awesome! I'll make my special recipe.",
            "Rest is important too!"
        });
        followUpResponses[CharacterManager.CharacterType.Athletic][DialogueCategory.Close].Add(new List<string> {
            "Let's race to the door!",
            "No worries, see you at the gym!"
        });
        followUpResponses[CharacterManager.CharacterType.Athletic][DialogueCategory.Close].Add(new List<string> {
            "Glad you think so too!",
            "Everyone needs solo time sometimes."
        });

        // Wild Girl - Close (Going home theme)
        characterQuestions[CharacterManager.CharacterType.WildType][DialogueCategory.Close].Clear();
        characterQuestions[CharacterManager.CharacterType.WildType][DialogueCategory.Close].AddRange(new List<string> {
            "Want to continue the adventure at my place tonight?",
            "Should we end this wild night together at home?",
            "How about we walk home and see where the night takes us?"
        });
        followUpOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Close].Clear();
        followUpOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Close].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Absolutely, let's keep the adventure going!", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close },
            new DialogueOption { Text = "I think I've had enough adventure for one night.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Close }
        });
        followUpOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Close].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Yes, let's make this night unforgettable.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close },
            new DialogueOption { Text = "I should probably call it a night.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Close }
        });
        followUpOptions[CharacterManager.CharacterType.WildType][DialogueCategory.Close].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Let's go! The night is still young.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close },
            new DialogueOption { Text = "Maybe another time, I need to rest.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Close }
        });
        followUpResponses[CharacterManager.CharacterType.WildType][DialogueCategory.Close].Clear();
        followUpResponses[CharacterManager.CharacterType.WildType][DialogueCategory.Close].Add(new List<string> {
            "You never know what will happen next.",
            "Maybe next time, wild one."
        });
        followUpResponses[CharacterManager.CharacterType.WildType][DialogueCategory.Close].Add(new List<string> {
            "That's the spirit!",
            "Sleep well, troublemaker."
        });
        followUpResponses[CharacterManager.CharacterType.WildType][DialogueCategory.Close].Add(new List<string> {
            "I like your energy.",
            "Rest up, the next adventure awaits."
        });

        // Career Woman - Intimacy
        characterQuestions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Intimacy].Clear();
        characterQuestions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Intimacy].AddRange(new List<string> {
            "What does intimacy mean to you?",
            "Do you find it easy to open up to someone after a long day at work?",
            "What's the most romantic thing you've done for someone?"
        });
        followUpOptions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Intimacy].Clear();
        followUpOptions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Intimacy].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Intimacy is about sharing your true self.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Intimacy },
            new DialogueOption { Text = "I don't have time for intimacy.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Intimacy }
        });
        followUpOptions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Intimacy].Add(new List<DialogueOption> {
            new DialogueOption { Text = "If I trust someone, yes, I can open up.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Intimacy },
            new DialogueOption { Text = "No, I keep my work and personal life separate.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Intimacy }
        });
        followUpOptions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Intimacy].Add(new List<DialogueOption> {
            new DialogueOption { Text = "I once surprised someone with a weekend getaway.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Intimacy },
            new DialogueOption { Text = "I'm not really the romantic type.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Intimacy }
        });
        followUpResponses[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Intimacy].Clear();
        followUpResponses[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Intimacy].Add(new List<string> {
            "That's a strong answer. I respect that.",
            "Maybe you'll find time for it one day."
        });
        followUpResponses[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Intimacy].Add(new List<string> {
            "Trust is the foundation of everything.",
            "Boundaries are important too."
        });
        followUpResponses[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Intimacy].Add(new List<string> {
            "That sounds amazing!",
            "Not everyone is, and that's okay."
        });

        // Career Woman - Close (Going home theme)
        characterQuestions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Close].Clear();
        characterQuestions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Close].AddRange(new List<string> {
            "Would you like to end the night with a cup of tea at my place?",
            "Should we walk home together and talk about our dreams?",
            "Do you think a successful day should end with good company at home?"
        });
        followUpOptions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Close].Clear();
        followUpOptions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Close].Add(new List<DialogueOption> {
            new DialogueOption { Text = "I'd love to, tea sounds perfect after a long day.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close },
            new DialogueOption { Text = "Maybe another time, I have an early meeting.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Close }
        });
        followUpOptions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Close].Add(new List<DialogueOption> {
            new DialogueOption { Text = "That sounds wonderful, let's go.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close },
            new DialogueOption { Text = "I think I'll head home alone tonight.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Close }
        });
        followUpOptions[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Close].Add(new List<DialogueOption> {
            new DialogueOption { Text = "Absolutely, good company is the best way to end the day.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Close },
            new DialogueOption { Text = "Sometimes I just want to relax alone.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Close }
        });
        followUpResponses[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Close].Clear();
        followUpResponses[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Close].Add(new List<string> {
            "You deserve a relaxing night.",
            "Work comes first, I understand."
        });
        followUpResponses[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Close].Add(new List<string> {
            "Let's make it a memorable walk.",
            "Alone time is important too."
        });
        followUpResponses[CharacterManager.CharacterType.CareerWoman][DialogueCategory.Close].Add(new List<string> {
            "I couldn't agree more!",
            "Everyone needs a break sometimes."
        });

        // --- BONUS KARAKTERLER: AttentionSeeker ve Feminist ---
        // Opening: Hemen reddedilecek diyaloglar
        dialogueOptions[CharacterManager.CharacterType.AttentionSeeker][DialogueCategory.Opening].Clear();
        dialogueOptions[CharacterManager.CharacterType.AttentionSeeker][DialogueCategory.Opening].Add(new DialogueOption {
            Text = "Hey! Look at me! Aren't I the most interesting person here?",
            SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Opening });
        dialogueOptions[CharacterManager.CharacterType.AttentionSeeker][DialogueCategory.Opening].Add(new DialogueOption {
            Text = "I get all the attention, you know. Want to compete?",
            SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Opening });

        dialogueOptions[CharacterManager.CharacterType.Feminist][DialogueCategory.Opening].Clear();
        dialogueOptions[CharacterManager.CharacterType.Feminist][DialogueCategory.Opening].Add(new DialogueOption {
            Text = "I hope you're not going to mansplain anything tonight.",
            SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Opening });
        dialogueOptions[CharacterManager.CharacterType.Feminist][DialogueCategory.Opening].Add(new DialogueOption {
            Text = "Equality is important to me. Are you an ally?",
            SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Opening });

        // Diğer kategorilerde (Premise, Qualification, Narrative, Sexualization, Intimacy, Close) bu karakterler için diyalog eklenmeyecek.
        foreach (var category in System.Enum.GetValues(typeof(DialogueCategory)))
        {
            if ((DialogueCategory)category != DialogueCategory.Opening)
            {
                dialogueOptions[CharacterManager.CharacterType.AttentionSeeker][(DialogueCategory)category].Clear();
                dialogueOptions[CharacterManager.CharacterType.Feminist][(DialogueCategory)category].Clear();
            }
        }

        // --- DESPERATE GIRL ---
        dialogueOptions[CharacterManager.CharacterType.DesperateGirl][DialogueCategory.Opening].Clear();
        dialogueOptions[CharacterManager.CharacterType.DesperateGirl][DialogueCategory.Opening].Add(new DialogueOption {
            Text = "I can't find my friend... Would you walk me home?",
            SuccessChance = 1f, InterestChange = 3, TrustChange = 2, CompatibilityChange = 2, Category = DialogueCategory.Opening });
        dialogueOptions[CharacterManager.CharacterType.DesperateGirl][DialogueCategory.Opening].Add(new DialogueOption {
            Text = "It's been a rough night. I just want to go home. Will you come with me?",
            SuccessChance = 1f, InterestChange = 3, TrustChange = 2, CompatibilityChange = 2, Category = DialogueCategory.Opening });
        dialogueOptions[CharacterManager.CharacterType.DesperateGirl][DialogueCategory.Opening].Add(new DialogueOption {
            Text = "I feel so lost tonight... Would you mind keeping me company on the way home?",
            SuccessChance = 1f, InterestChange = 3, TrustChange = 2, CompatibilityChange = 2, Category = DialogueCategory.Opening });
        // Yanlış cevap
        dialogueOptions[CharacterManager.CharacterType.DesperateGirl][DialogueCategory.Opening].Add(new DialogueOption {
            Text = "Maybe you should just call a cab.",
            SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Opening });

        // Diğer kategorilerde diyalog eklenmeyecek.
        foreach (var category in System.Enum.GetValues(typeof(DialogueCategory)))
        {
            if ((DialogueCategory)category != DialogueCategory.Opening)
            {
                dialogueOptions[CharacterManager.CharacterType.DesperateGirl][(DialogueCategory)category].Clear();
            }
        }

        // DesperateGirl için rejectedResponses güncelle
        rejectedResponses[CharacterManager.CharacterType.DesperateGirl][DialogueCategory.Opening] = new List<string> {
            "She looks disappointed and walks away alone."
        };

        // Eve gidiş sahnesi ve müzik tetikleme: Opening'de başarılı seçim sonrası
        // (Bunu SelectDialogueOption fonksiyonunda, DesperateGirl ve Opening için özel olarak ekleyebilirsin)

        // --- BOYFRIEND GIRL (HasBoyfriend) ---
        dialogueOptions[CharacterManager.CharacterType.HasBoyfriend][DialogueCategory.Opening].Clear();
        // 3 doğru seçenek
        dialogueOptions[CharacterManager.CharacterType.HasBoyfriend][DialogueCategory.Opening].Add(new DialogueOption {
            Text = "Hey, you look like you could use some company tonight.",
            SuccessChance = 1f, InterestChange = 2, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Opening });
        dialogueOptions[CharacterManager.CharacterType.HasBoyfriend][DialogueCategory.Opening].Add(new DialogueOption {
            Text = "Can I buy you a drink?",
            SuccessChance = 1f, InterestChange = 2, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Opening });
        dialogueOptions[CharacterManager.CharacterType.HasBoyfriend][DialogueCategory.Opening].Add(new DialogueOption {
            Text = "You seem interesting, mind if I join you?",
            SuccessChance = 1f, InterestChange = 2, TrustChange = 1, CompatibilityChange = 1, Category = DialogueCategory.Opening });
        // 3 yanlış seçenek
        dialogueOptions[CharacterManager.CharacterType.HasBoyfriend][DialogueCategory.Opening].Add(new DialogueOption {
            Text = "You look bored, want to ditch this place?",
            SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Opening });
        dialogueOptions[CharacterManager.CharacterType.HasBoyfriend][DialogueCategory.Opening].Add(new DialogueOption {
            Text = "Are you single?",
            SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Opening });
        dialogueOptions[CharacterManager.CharacterType.HasBoyfriend][DialogueCategory.Opening].Add(new DialogueOption {
            Text = "Let's get out of here together.",
            SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = DialogueCategory.Opening });

        // Doğru seçeneklerden sonra kız kendini anlatacak (örnek follow-up responses)
        followUpResponses[CharacterManager.CharacterType.HasBoyfriend][DialogueCategory.Opening].Clear();
        followUpResponses[CharacterManager.CharacterType.HasBoyfriend][DialogueCategory.Opening].Add(new List<string> {
            "I actually have a boyfriend, but thank you for being so nice.",
            "I appreciate the offer, but I'm taken.",
            "You're sweet, but I'm not available tonight."
        });

        // Diğer kategorilerde diyalog eklenmeyecek.
        foreach (var category in System.Enum.GetValues(typeof(DialogueCategory)))
        {
            if ((DialogueCategory)category != DialogueCategory.Opening)
            {
                dialogueOptions[CharacterManager.CharacterType.HasBoyfriend][(DialogueCategory)category].Clear();
            }
        }

        // HasBoyfriend için rejectedResponses güncelle
        rejectedResponses[CharacterManager.CharacterType.HasBoyfriend][DialogueCategory.Opening] = new List<string> {
            "She gets up and leaves the club.", // 1. yanlış
            "She gets up and leaves the club.", // 2. yanlış
            "She shakes her head and turns away." // 3. yanlış
        };
    }

    public void SetCurrentCategory(DialogueCategory category)
    {
        currentCategory = category;
        UpdateCurrentOptions();
        correctChoicesInCurrentCategory = 0;
        wrongChoiceCounter[currentCategory] = 0;
    }

    private void UpdateCurrentOptions()
    {
        CharacterManager.CharacterType currentType = CharacterManager.Instance.GetCurrentCharacterStats() != null ? 
            CharacterManager.Instance.GetCurrentCharacterStats().CharacterType : CharacterManager.CharacterType.WildType;

        if (dialogueOptions.ContainsKey(currentType) && dialogueOptions[currentType].ContainsKey(currentCategory))
        {
            currentOptions = dialogueOptions[currentType][currentCategory];
        }
    }

    public List<DialogueOption> GetCurrentOptions()
    {
        return currentOptions;
    }

    public void SelectDialogueOption(DialogueOption option)
    {
        DialogueCategory cat = currentCategory;
        bool isCorrect = option.InterestChange > 0 || option.TrustChange > 0 || option.CompatibilityChange > 0;
        CharacterManager.CharacterType currentType = CharacterManager.Instance.GetCurrentCharacterStats() != null ? 
            CharacterManager.Instance.GetCurrentCharacterStats().CharacterType : CharacterManager.CharacterType.WildType;
        int qIdx = correctChoicesInCurrentCategory - 1;
        int optionIdx = 0;
        // Seçilen seçeneğin indexini bul
        if (currentOptions != null && currentOptions.Count > 0)
        {
            for (int i = 0; i < currentOptions.Count; i++)
            {
                if (currentOptions[i] == option)
                {
                    optionIdx = i;
                    break;
                }
            }
        }
        if (isCorrect)
        {
            correctChoicesInCurrentCategory++;
            wrongChoiceCounter[cat] = 0;
            // Kızın cevabı ve varsa soru göster
            if (characterQuestions[currentType][cat].Count > 0 && correctChoicesInCurrentCategory <= characterQuestions[currentType][cat].Count)
            {
                int qIdxLocal = correctChoicesInCurrentCategory - 1;
                string question = characterQuestions[currentType][cat][qIdxLocal];
                // Kızın follow-up cevabını göster
                if (followUpResponses.ContainsKey(currentType) && followUpResponses[currentType].ContainsKey(cat) && followUpResponses[currentType][cat].Count > qIdxLocal)
                {
                    var responses = followUpResponses[currentType][cat][qIdxLocal];
                    if (responses.Count > optionIdx)
                        UIManager.Instance.ShowCharacterResponse(responses[optionIdx]);
                }
                else
                {
                UIManager.Instance.ShowCharacterResponse(question);
                }
                // Oyuncuya iki seçenek sun
                if (followUpOptions[currentType][cat].Count > qIdxLocal)
                {
                    UIManager.Instance.UpdateDialogueOptions(followUpOptions[currentType][cat][qIdxLocal]);
                    return;
                }
            }
            if (correctChoicesInCurrentCategory >= 3)
            {
                // Sonraki bölüme geç
                currentDialogueIndex++;
                if (currentDialogueIndex < dialogueSequence.Length)
                {
                    correctChoicesInCurrentCategory = 0;
                    SetCurrentCategory(dialogueSequence[currentDialogueIndex]);
                }
                else
                {
                    // Mutlu son
                    UIManager.Instance.ShowHappyEnding("You and the girl walk into the house together, smiling. The adventure continues...");
                    AudioManager.Instance.PlayMusic(AudioManager.Instance.happyEndingTheme);
                }
            }
        }
        else
        {
            wrongChoiceCounter[cat]++;
            // Kızın rejected cevabı göster
            int idx = Mathf.Min(wrongChoiceCounter[cat] - 1, rejectedResponses[currentType][cat].Count - 1);
            string rejectedText = rejectedResponses[currentType][cat][idx];
            UIManager.Instance.ShowCharacterResponse(rejectedText);
            if (wrongChoiceCounter[cat] >= 2)
            {
                // Kız ortamı terk eder, oyun biter
                UIManager.Instance.ShowGameOverWithMessage("She leaves, and you're left alone. Maybe next time!");
                AudioManager.Instance.PlayMusic(AudioManager.Instance.rejectedTheme);
            }
            else
            {
                // Aynı bölümün başına dön
                correctChoicesInCurrentCategory = 0;
                SetCurrentCategory(cat);
            }
        }
    }

    public void ProgressDialogue()
    {
        // Move to next dialogue category
        int currentIndex = (int)currentCategory;
        int nextIndex = (currentIndex + 1) % System.Enum.GetValues(typeof(DialogueCategory)).Length;
        SetCurrentCategory((DialogueCategory)nextIndex);
    }

    public void ShowHappyEnding(string message)
    {
        UIManager.Instance.HideAllPanels();
        happyEndingPanel.SetActive(true);
        happyEndingText.text = message;
        // İstersen burada bir müzik veya animasyon başlatabilirsin
        PlaySceneCompleteMusic();
    }

    public void ShowGameOverWithMessage(string message)
    {
        UIManager.Instance.HideAllPanels();
        gameOverPanel.SetActive(true);
        gameOverText.text = message;
        // Rejected loop müziği veya başka bir efekt başlatabilirsin
        PlayRejectedLoopMusic();
    }

    public void ShowFollowUpOptions(CharacterManager.CharacterType type, DialogueCategory category, int questionIndex)
    {
        // Örnek: Her soruya iki seçenek (biri doğru, biri yanlış)
        List<DialogueOption> followUpOptions = new List<DialogueOption>();
        if (type == CharacterManager.CharacterType.GoodGirl && category == DialogueCategory.Opening)
        {
            if (questionIndex == 0)
            {
                followUpOptions.Add(new DialogueOption { Text = "I love science, especially biology.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = category });
                followUpOptions.Add(new DialogueOption { Text = "I never liked school.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = category });
            }
            else if (questionIndex == 1)
            {
                followUpOptions.Add(new DialogueOption { Text = "Only when I need a change of scenery.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = category });
                followUpOptions.Add(new DialogueOption { Text = "No, I just like the coffee.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = category });
            }
            else if (questionIndex == 2)
            {
                followUpOptions.Add(new DialogueOption { Text = "English was always my favorite.", SuccessChance = 1f, InterestChange = 1, TrustChange = 1, CompatibilityChange = 1, Category = category });
                followUpOptions.Add(new DialogueOption { Text = "I never paid attention in class.", SuccessChance = 0f, InterestChange = 0, TrustChange = 0, CompatibilityChange = 0, Category = category });
            }
        }
        // ... diğer karakterler ve kategoriler için de eklenebilir ...
        UIManager.Instance.UpdateDialogueOptions(followUpOptions);
    }

    // Oyuncu evden çıkıp kulüp kapısına yürür
    public void CheckPlayerAtClubEntrance()
    {
        if (player.position == clubEntrance.position)
        {
            ShowDialogue("Bodyguard", "Hey, I know you! Come on in.");
            // Kuyruktakiler şaşırır (isteğe bağlı animasyon/diyalog)
            AnimateBodyguardStepAside();
            AnimatePlayerEnterClub();
            LoadScene("ClubInterior");
        }
    }

    public void PlaySceneCompleteMusic() { }
    public void PlayRejectedLoopMusic() { }
    public void ShowDialogue(string who, string what) { }
    public void AnimateBodyguardStepAside() { }
    public void AnimatePlayerEnterClub() { }
    public void LoadScene(string sceneName) { }
    public Transform player;
    public Transform clubEntrance;
} // DialogueManager sınıfı bitti