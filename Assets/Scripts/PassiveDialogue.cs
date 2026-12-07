using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PassiveDialogue : MonoBehaviour
{
    [SerializeField] private TextBehavior textBehavior;
    [SerializeField] public CinemachineCamera clockCamera;
    [SerializeField] public CinemachineCamera bossCamera;
    [SerializeField] public CinemachineCamera mechanismCamera;
    [SerializeField] public CinemachineCamera junkyardMechanismCamera;
    [SerializeField] public CinemachineCamera leverCamera;


    [SerializeField] public GameObject junkyardBarrier;

    [SerializeField] public SwissCollect swissCollect;
    [SerializeField] public RepairClock repairClock;

    [SerializeField] public FadeScreen fadeScreen;

    public bool bossTalked;
    public bool evening;
    public bool mechanismChecked;
    public bool eveningClockChecked;
    private bool isWaiting;
    public bool endGame;

    private string[] lines;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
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
            mechanismCamera.Priority = 5;
            junkyardMechanismCamera.Priority = 5;
            leverCamera.Priority = 5;
        }
        if (evening == true)
        {
            junkyardBarrier.SetActive(false);
        }
        if (endGame == true && !isWaiting)
        {
            StartCoroutine(WaitAndClear());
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

        eveningClockChecked = true;
    }

    public void MechanismCheck()
    {
        mechanismCamera.Priority = 20;
        
        lines = new string[2];
        lines[0] = "This mechanism seems to be broken.";
        lines[1] = "Maybe I can find a spare part in the junkyard behind the neighborhood.";

        textBehavior.StartDialogue(lines, "You");

        mechanismChecked = true;
    }

    public void JunkyardBlocked()
    {
        lines = new string[2];
        lines[0] = "Why am I going to the junkyard?";
        lines[1] = "I'm going to be late for work.";

        textBehavior.StartDialogue(lines, "You");
    }

    public void SwissCollected()
    {
        lines = new string[2];
        lines[0] = "I found the missing part!";
        lines[1] = "Now I can go and fix the clock!";

        textBehavior.StartDialogue(lines, "You");
    }

    public void RepairClock()
    {
        if (swissCollect.swissCollected == true)
        {
            repairClock.Repair();

            clockCamera.Priority = 20;

            lines = new string[2];
            lines[0] = "That fixed it! The clock shows the correct time again!";
            lines[1] = "Peace is now restored in Squeaksville!";
        }
        else
        {
            lines = new string[1];
            lines[0] = "I can't fix the clock, I need to find the missing part first.";
        }
        

        textBehavior.StartDialogue(lines, "You");
    }

    public void MechanismClue()
    {
        junkyardMechanismCamera.Priority = 20;
        
        lines = new string[2];
        lines[0] = "I think I see the part I need under that pile of sheet metal!";
        lines[1] = "Now how do I get to it?";

        textBehavior.StartDialogue(lines, "You");
    }
    IEnumerator WaitAndClear()
    {
        isWaiting = true;
    
        yield return new WaitForSeconds(2f); 
        
        fadeScreen.FadeToBlack();

        yield return new WaitForSeconds(2f); 
    
        SceneManager.LoadScene(2);
    }  
}
