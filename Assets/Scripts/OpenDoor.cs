using System.Collections;
using UnityEngine;

public class OpenDoor : MonoBehaviour
{
    [SerializeField] bool isDoorOpen = false;
    bool canInteract = false;                         // set by mouse events
    [SerializeField] float doorCooldown = 3f;
    float nextInteractTime = 0f;
    [SerializeField] AudioSource openDoorSound;
    [SerializeField] AudioSource closeDoorSound; // use a different clip from openDoorSound
    [SerializeField] GameObject theDoor;
    [SerializeField] GameObject whiteLady;
    [SerializeField] AudioSource whiteLadyScream; // assign a scream sound for the white lady

    void Update()
    {
        // only react when player is looking at this door
        if (canInteract && Input.GetKeyDown(KeyCode.E) && Time.time >= nextInteractTime)
        {
            if (isDoorOpen)
            {
                StartCoroutine(ClosingDoor());
                nextInteractTime = Time.time + doorCooldown;
            }
            else
            {
                StartCoroutine(OpeningDoor());
                nextInteractTime = Time.time + doorCooldown;
            }
        }
    }
    void OnMouseOver()
    {
        if (PlayerCasting.distanceFromTarget < 16)
        {
            canInteract = true;
            UIController.uiActive = true;
            if (isDoorOpen)
            {
                UIController.actionText = "Close Door";
                UIController.commandText = "Close";
            }
            else
            {
                UIController.actionText = "Open Door";
                UIController.commandText = "Open";
            }
        }
        else
        {
            canInteract = false;
            UIController.actionText = "";
            UIController.commandText = "";
            UIController.uiActive = false;
        }
    }
    void OnMouseExit()
    {
        canInteract = false;
        UIController.actionText = "";
        UIController.commandText = "";
        UIController.uiActive = false;
    }

    IEnumerator OpeningDoor()
    {
        openDoorSound.Play();
        theDoor.GetComponent<Animator>().Play("WoodenDoorOpen");
        isDoorOpen = true;
        whiteLady.GetComponent<Animator>().Play("WhiteLady");
        yield return new WaitForSeconds(0.6f);
        whiteLadyScream.Play();
        yield return new WaitForSeconds(2);
    }

    IEnumerator ClosingDoor()
    {
        closeDoorSound.Play();
        theDoor.GetComponent<Animator>().Play("WoodenDoorClose");
        isDoorOpen = false;
        yield return new WaitForSeconds(2);
    }

}
