using System.Collections;
using UnityEngine;

public class CandlePickUp : MonoBehaviour
{
    [SerializeField] bool canPick;
    
    [SerializeField] GameObject textOnScreen;
    [SerializeField] GameObject tableCandle;
    [SerializeField] GameObject handCandle;
    
    void Update()
    {
        if (canPick == true)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                this.GetComponent<BoxCollider>().enabled = false;
                tableCandle.SetActive(false);
                handCandle.SetActive(true);
                // clear pickup UI immediately after picking up
                UIController.actionText = "";
                UIController.commandText = "";
                UIController.uiActive = false;
            }
        }
    }
    void OnMouseOver()
    {
        if(PlayerCasting.distanceFromTarget < 16)
        {
            canPick = true;
            UIController.actionText = "Candle";
            UIController.commandText = "Pick Up";
            UIController.uiActive = true;
        }
        else
        {
            canPick = false;
            UIController.actionText = "";
            UIController.commandText = "";
            UIController.uiActive = false;
        }
    }
    void OnMouseExit()
    {
        canPick = false;
        UIController.actionText = "";
        UIController.commandText = "";
        UIController.uiActive = false;
    }
    
}

