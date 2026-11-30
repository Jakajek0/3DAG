using UnityEngine;

public class PassiveDialogue : MonoBehaviour
{
    [SerializeField] private TextBehavior textBehavior;

    private string[] lines;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lines = new string[2];
        lines[0] = "What a wonderful day to be alive in the wonderful town of Squeaksville!";
        lines[1] = "Time to do my duty at the pride of Squeaksville, the Cheese Factory!";

        textBehavior.StartDialogue(lines);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
