using Unity.VisualScripting; 
using UnityEngine;

public class MachineOn : MonoBehaviour
{
    [SerializeField] private NPCInteract Interact;

    [SerializeField] private GameObject lever;
    [SerializeField] private GameObject knob;

    [SerializeField] private GameObject cheese;
    
    private Animator leverAnim;
    private Animator knobAnim;

    private Animator cheeseAnim;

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
        
    }

    public void ActivateMachine()
    {
        leverAnim.SetTrigger("isPulled");
        knobAnim.SetTrigger("Rotating");

        Interact.dialogueLines[0] = "That's weird. I thought I was on time. The clock said it was 8 AM.";
        Interact.dialogueLines[1] = "I should check out the clock after work.";

        cheeseAnim.SetTrigger("Activate");
    }
}
