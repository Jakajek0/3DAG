using UnityEngine;
using Unity.Cinemachine;

public class PlayerCollisions : MonoBehaviour
{
    // Door Animator
    //[SerializeField] private GameObject door; // An open slot in the Inspector to drag the hinge object into

    //private Animator doorAnimator;

    // Door timer
    //[Header("Door timer")]
    //private bool startDoorTimer = false;
    //private float doorTimer = 0.0f;
    //[SerializeField] private float doorOpenTime = 3.0f;

    // Door sounds
    //[SerializeField] private AudioClip doorOpenSound;
    //[SerializeField] private AudioClip doorShutSound;
    private AudioSource audio; // Will hold the AudioSource component

    //bool doorIsOpen = false;

    // Battery Sound
    [SerializeField] private AudioClip pickupCollectSound;

    [SerializeField] private PassiveDialogue passiveDialogue;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //doorAnimator = door.GetComponent<Animator>();
        audio = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        // Run a door timer
        /*if (startDoorTimer)
        {
            doorTimer += Time.deltaTime;
        }
        if (doorTimer >= doorOpenTime)
        {
            ShutDoor(); // This calls the custom method below

            doorTimer = 0.0f;
        }*/
    }

    // Collision detection
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Check if the player hits an object with the houseDoor tag
        /*if (hit.gameObject.CompareTag("clockDoor"))
        {
            OpenDoor();
        }*/
    }

    // Custom open door method
    /*private void OpenDoor()
    {
        if(!doorIsOpen)
        {
            audio.PlayOneShot(doorOpenSound);

            doorIsOpen = true;
        }
        

        // Set Animator parameter
        doorAnimator.SetBool("doorOpen", true);

        startDoorTimer = true;
    }

    // Custom shut door method
    private void ShutDoor()
    {
        if(doorIsOpen)
        {
            audio.PlayOneShot(doorShutSound);

            doorIsOpen = false;
        }

        // Set Animator parameter
        doorAnimator.SetBool("doorOpen", false);
    }*/

    // Pickup collection
    void OnTriggerEnter(Collider coll)
    {
        if (coll.gameObject.CompareTag("pickup"))
        {
            PickupCollect.pickupAmount++;

            audio.PlayOneShot(pickupCollectSound);

            Destroy(coll.gameObject);
        }
        if (coll.gameObject.CompareTag("clockLook"))
        {
            passiveDialogue.ClockLook();

            Destroy(coll.gameObject);
        }
        if (coll.gameObject.CompareTag("youreLate"))
        {
            passiveDialogue.bossCamera.Priority = 20;

            if (passiveDialogue.bossTalked == false)
            {
                passiveDialogue.YoureLate();
            }

            Destroy(coll.gameObject);
        }
        if (coll.gameObject.CompareTag("eveningClockCheck"))
        {   
            if (passiveDialogue.evening == true)
            {
                passiveDialogue.EveningClockCheck();

                Destroy(coll.gameObject);
            }
        }
        if (coll.gameObject.CompareTag("mechanismCheck"))
        {   
            if (passiveDialogue.evening == true && passiveDialogue.eveningClockChecked == true)
            {
                passiveDialogue.MechanismCheck();

                Destroy(coll.gameObject);
            }
        }
        if (coll.gameObject.CompareTag("junkyardEntrance"))
        {
            if (passiveDialogue.evening == false)
            {
                passiveDialogue.JunkyardBlocked();
            }
        }
        if (coll.gameObject.CompareTag("swiss"))
        {
            passiveDialogue.swissCollect.swissCollected = true;
        }
        if (coll.gameObject.CompareTag("mechanismClue"))
        {
            passiveDialogue.MechanismClue();

            Destroy(coll.gameObject);
        }
    }
}
