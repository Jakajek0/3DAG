using UnityEngine;
using UnityEngine.UI;

public class SwissCollect : MonoBehaviour
{
    [SerializeField] PassiveDialogue passiveDialogue;
    
    [SerializeField] Sprite swiss;
    [SerializeField] Sprite swisscollected;
    
    [SerializeField] GameObject swissObject;
    
    public static Image swissHud;

    public bool swissCollected = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Find the GameObject
        swissHud = gameObject.GetComponentInChildren<Image>();

        swissCollected = false;

        swissHud.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (swissCollected)
        {
            swissHud.sprite = swisscollected;

            swissHud.enabled = true;

            swissObject.SetActive(false);
        }
        else if (passiveDialogue.mechanismChecked == true)
        {
            swissHud.sprite = swiss;
            
            swissObject.SetActive(true);

            swissHud.enabled = true;
        }
        else
        {
            swissHud.sprite = swiss;
            
            swissObject.SetActive(true);

            swissHud.enabled = false;
        }
    }
}
