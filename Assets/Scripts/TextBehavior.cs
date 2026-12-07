using System.Collections;
using UnityEngine;
using TMPro;

public class TextBehavior : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public TextMeshProUGUI talker;
    public float textSpeed = 0.05f;


    [SerializeField] private FadeScreen fadeScreen;
    [SerializeField] private NPCInteract npcInteract;
    [SerializeField] private PassiveDialogue passiveDialogue;


    private string[] lines;
    private int index;
    public bool isDialogueActive { get; private set; }

    void Awake()
    {
        // Awake runs before Start, preventing race conditions if triggered early
        if (!isDialogueActive)
        {
            gameObject.SetActive(false);
        }
    }
    
    void Start()
    {
        
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (textComponent.text == lines[index])
            {
                NextLine();
            }
            else
            {
                StopAllCoroutines();
                textComponent.text = lines[index];
            }
        }
    }

    // Now accepts lines directly from whichever NPC you talk to
    public void StartDialogue(string[] npcLines, string talkerName)
    {
        lines = npcLines;
        index = 0;
        textComponent.text = string.Empty;
        isDialogueActive = true;
        talker.text = talkerName;
        gameObject.SetActive(true);

        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        foreach (char c in lines[index].ToCharArray())
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    void NextLine()
    {
        if (index < lines.Length - 1)
        {
            index++;
            textComponent.text = string.Empty;
            StartCoroutine(TypeLine());
        }
        else
        {
            isDialogueActive = false;
            gameObject.SetActive(false);
            textComponent.text = string.Empty;
            talker.text = string.Empty;

            
            if (npcInteract.machineOn != null && lines[0] == "That's weird. I thought I was on time. The clock said it was 8 AM.")
            {
                fadeScreen.faded = true;
                fadeScreen.FadeToBlack();
            }
            if (lines[0] == "That fixed it! The clock shows the correct time again!")   
            {
                passiveDialogue.endGame = true;
                fadeScreen.FadeToBlack();
            }
        }
    }
}
