using UnityEngine;
using Unity.Cinemachine;

public class PassiveDialogue : MonoBehaviour
{
    [SerializeField] private TextBehavior textBehavior;
    [SerializeField] public CinemachineCamera clockCamera;

    [SerializeField] public CinemachineCamera bossCamera;

    [SerializeField] public GameObject eveningClockCheck;

    public bool bossTalked;
    public bool evening;

    private string[] lines;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        eveningClockCheck.SetActive(false);
        lines = new string[2];
        lines[0] = "What a wonderful day to be alive in the wonderful town of Squeaksville!";
        lines[1] = "Time to do my duty and go to work at the pride of Squeaksville, the Cheese Factory!";

        textBehavior.StartDialogue(lines, "You");
    }

    // Update is called once per frame
    void Update()
    {
        if (textBehavior.isDialogueActive == false)
        {
            clockCamera.Priority = 5;
            bossCamera.Priority = 5;
        }
        if (evening == true)
        {
            eveningClockCheck.SetActive(true);
        }
    }

    public void ClockLook()
    {
        clockCamera.Priority = 20;
        
        lines = new string[1];
        lines[0] = "Wow, it's still before 8 AM! I'm finally going to be on time for work!";

        textBehavior.StartDialogue(lines, "You");
    }

    public void YoureLate()
    {
        bossCamera.Priority = 20;

        if (bossTalked == false)
        {
            bossTalked = true;
            lines = new string[4];
            lines[0] = "Oy, you're late. Again.";
            lines[1] = "I would say this is you're last warning,";
            lines[2] = "but the company will literally collapse if we fire any more mice.";
            lines[3] = "Now get to work! You're on conveyor belt duty today.";
        }
        else
        {
            lines = new string[1];
            lines[0] = "What do you want?";
        }

        textBehavior.StartDialogue(lines, "Boss");
    }

    public void TimeChange()
    {
        lines = new string[2];
        lines[0] = "Okay, my shift is over.";
        lines[1] = "I should go look at the clock now.";

        textBehavior.StartDialogue(lines, "You");
    }

    public void EveningClockCheck()
    {
        clockCamera.Priority = 20;
        
        lines = new string[2];
        lines[0] = "Wait, the clock says the same time!? It must be broken!";
        lines[1] = "The town is going to be in trouble if this isn't fixed soon!";

        textBehavior.StartDialogue(lines, "You");
    }

    public void MechanismCheck()
    {
        clockCamera.Priority = 20;
        
        lines = new string[2];
        lines[0] = "This mechanism seems to be broken.";
        lines[1] = "Maybe I can find a spare part in the junkyard behind the neighborhood.";

        textBehavior.StartDialogue(lines, "You");
    }
}
