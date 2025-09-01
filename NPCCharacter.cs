using UnityEngine;
using System.Collections.Generic;
using System.IO;

public class NPCCharacter : MonoBehaviour
{
    [System.Serializable]
    public class NPCData
    {
        public CharacterManager.CharacterType Type;
        public GameObject Model;
        public Material[] Materials;
        public GameObject[] Accessories;
        public string Name;
        public string Background;
        public string[] Hobbies;
        public string[] Fears;
        public string[] Dreams;
    }

    public NPCData[] NPCOptions;
    private NPCData currentNPC;
    private Animator animator;

    // Dialogue options dictionary
    private Dictionary<CharacterManager.CharacterType, Dictionary<DialogueManager.DialogueCategory, List<DialogueManager.DialogueOption>>> dialogueOptions
        = new Dictionary<CharacterManager.CharacterType, Dictionary<DialogueManager.DialogueCategory, List<DialogueManager.DialogueOption>>>();

    // NPC States
    public enum NPCState
    {
        Neutral,
        Interested,
        Bored,
        Rejected
    }
    private NPCState currentState;

    private void Start()
    {
        animator = GetComponent<Animator>();
        currentState = NPCState.Neutral;
    }

    public void InitializeNPC(CharacterManager.CharacterType type)
    {
        foreach (var npc in NPCOptions)
        {
            if (npc.Type == type)
            {
                currentNPC = npc;
                ApplyNPCData();
                break;
            }
        }
    }

    private void ApplyNPCData()
    {
        if (currentNPC != null)
        {
            // Disable all models first
            foreach (var npc in NPCOptions)
            {
                npc.Model.SetActive(false);
            }

            // Enable selected model
            currentNPC.Model.SetActive(true);

            // Apply materials
            var renderer = currentNPC.Model.GetComponent<Renderer>();
            if (renderer != null && currentNPC.Materials.Length > 0)
            {
                renderer.materials = currentNPC.Materials;
            }

            // Enable selected accessories
            foreach (var accessory in currentNPC.Accessories)
            {
                accessory.SetActive(true);
            }
        }
    }

    public void UpdateNPCState(NPCState newState)
    {
        currentState = newState;
        UpdateAnimation();
    }

    private void UpdateAnimation()
    {
        if (animator != null)
        {
            switch (currentState)
            {
                case NPCState.Interested:
                    animator.SetTrigger("Interested");
                    break;
                case NPCState.Bored:
                    animator.SetTrigger("Bored");
                    break;
                case NPCState.Rejected:
                    animator.SetTrigger("Rejected");
                    break;
                default:
                    animator.SetTrigger("Neutral");
                    break;
            }
        }
    }

    public void ReactToDialogue(float successChance)
    {
        if (successChance >= 0.8f)
        {
            UpdateNPCState(NPCState.Interested);
        }
        else if (successChance <= 0.3f)
        {
            UpdateNPCState(NPCState.Bored);
        }
        else
        {
            UpdateNPCState(NPCState.Neutral);
        }
    }

    public string GetNPCName()
    {
        return currentNPC != null ? currentNPC.Name : "Unknown";
    }

    public string GetNPCBackground()
    {
        return currentNPC != null ? currentNPC.Background : "No background available";
    }

    public CharacterManager.CharacterType GetNPCType()
    {
        return currentNPC != null ? currentNPC.Type : CharacterManager.CharacterType.WildType;
    }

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

    private void LoadDialogueOptionsFromJSON()
    {
        TextAsset jsonFile = Resources.Load<TextAsset>("DialogueData");
        if (jsonFile == null) return;

        var data = JsonUtility.FromJson<Dictionary<string, DialogueOptionList>>(jsonFile.text);
        foreach (var kvp in data)
        {
            CharacterManager.CharacterType type = (CharacterManager.CharacterType)System.Enum.Parse(typeof(CharacterManager.CharacterType), kvp.Key);
            if (!dialogueOptions.ContainsKey(type))
                dialogueOptions[type] = new Dictionary<DialogueManager.DialogueCategory, List<DialogueManager.DialogueOption>>();

            dialogueOptions[type][DialogueManager.DialogueCategory.Opening] = kvp.Value.Opening;
            dialogueOptions[type][DialogueManager.DialogueCategory.Premise] = kvp.Value.Premise;
            dialogueOptions[type][DialogueManager.DialogueCategory.Qualification] = kvp.Value.Qualification;
            dialogueOptions[type][DialogueManager.DialogueCategory.Narrative] = kvp.Value.Narrative;
            dialogueOptions[type][DialogueManager.DialogueCategory.Sexualization] = kvp.Value.Sexualization;
            dialogueOptions[type][DialogueManager.DialogueCategory.Close] = kvp.Value.Close;
        }
    }

    public void ReactToDialogueOption(DialogueManager.DialogueOption option)
    {
        if (option.Text.Contains(currentNPC.Hobbies[0]))
        {
            CharacterManager.Instance.UpdateInterestLevel(2);
        }

        ReactToDialogue(option.SuccessChance);
    }
} 