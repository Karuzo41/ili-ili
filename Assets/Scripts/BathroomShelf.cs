using System.Collections;
using UnityEngine;

public class BathroomShelf : MonoBehaviour
{
    [SerializeField] bool isDoorOpen = false;
    bool canInteract = false;
    [SerializeField] AudioSource creakDoor;
    
    [SerializeField] GameObject theDoor;

    void Update()
    {
        if (canInteract && Input.GetKeyDown(KeyCode.E))
        {
            if (isDoorOpen)
            {
                StartCoroutine(ClosingDoor());
            }
            else
            {
                StartCoroutine(OpeningDoor());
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
        theDoor.GetComponent<Animator>().Play("BathroomShelfOpen");
        isDoorOpen = true;
        yield return new WaitForSeconds(2);
    }

    IEnumerator ClosingDoor()
    {
        creakDoor.Play();
        theDoor.GetComponent<Animator>().Play("BathroomShelfClose");
        isDoorOpen = false;
        yield return new WaitForSeconds(2);
    }

}
