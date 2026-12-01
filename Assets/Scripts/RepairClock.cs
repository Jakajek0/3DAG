using UnityEngine;

public class RepairClock : MonoBehaviour
{
    [SerializeField] public GameObject brokenSwiss;
    [SerializeField] public GameObject repairedSwiss;
    [SerializeField] public GameObject minuteHand;
    [SerializeField] public GameObject hourHand;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Repair()
    {
        brokenSwiss.SetActive(false);
        repairedSwiss.SetActive(true);

        minuteHand.transform.localPosition = new Vector3(0.12f, 13.88f, 6.728691f);
        hourHand.transform.localPosition = new Vector3(-2.39f, 6.58f, 6.728691f);
        minuteHand.transform.localRotation = Quaternion.Euler(0f, 0f, -10.691f);
        hourHand.transform.localRotation = Quaternion.Euler(0f, 0f, -60f);
    }
}
