using Unity.VisualScripting; 
using UnityEngine;
using System.Collections;

public class MachineOn : MonoBehaviour
{
    [SerializeField] private NPCInteract Interact;

    [SerializeField] private PassiveDialogue passiveDialogue;

    [SerializeField] private GameObject lever;
    [SerializeField] private GameObject knob;

    [SerializeField] private GameObject cheese;

    [SerializeField] private FadeScreen fadeScreen;

    [SerializeField] private LightingAngle lightingAngle;
    
    private Animator leverAnim;
    private Animator knobAnim;

    private Animator cheeseAnim;

    private bool isWaiting;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        leverAnim = lever.GetComponent<Animator>();
        knobAnim = knob.GetComponent<Animator>();

        cheeseAnim = cheese.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (fadeScreen.faded == true && !isWaiting)
        {
            StartCoroutine(WaitAndClear());
        }
    }

    public void ActivateMachine()
    {
        leverAnim.SetTrigger("isPulled");
        knobAnim.SetTrigger("Rotating");

        Interact.dialogueLines[0] = "That's weird. I thought I was on time. The clock said it was 8 AM.";
        Interact.dialogueLines[1] = "I should check out the clock after work.";

        cheeseAnim.SetTrigger("Activate");
    }

    IEnumerator WaitAndClear()
    {
        isWaiting = true;
    
        yield return new WaitForSeconds(2f); 
    
        fadeScreen.FadeToClear();
        fadeScreen.faded = false; // Reset this so it doesn't immediately trigger again
        isWaiting = false;

        lightingAngle.Evening();
        passiveDialogue.evening = true;

        passiveDialogue.TimeChange();
    }   
}
