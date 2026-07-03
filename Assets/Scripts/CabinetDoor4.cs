using System.Collections;
using UnityEngine;

public class CabinetDoor4 : MonoBehaviour
{
    [SerializeField] bool isDoorOpen = false;
    bool canInteract = false;
    [SerializeField] float doorCooldown = 3f;
    float nextInteractTime = 0f;
    [SerializeField] AudioSource creakDoor;
    
    [SerializeField] GameObject theDoor;

    void Update()
    {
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
                UIController.actionText = "";
                UIController.commandText = "Close";
            }
            else
            {
                UIController.actionText = "";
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
        creakDoor.Play();
        theDoor.GetComponent<Animator>().Play("CabionetDoor4Open");
        isDoorOpen = true;
        yield return new WaitForSeconds(2);
    }

    IEnumerator ClosingDoor()
    {
        creakDoor.Play();
        theDoor.GetComponent<Animator>().Play("CabinetDoor4Close");
        isDoorOpen = false;
        yield return new WaitForSeconds(2);
    }

}
