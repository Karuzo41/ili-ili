using UnityEngine;
using System.Collections.Generic;

public enum KeyType { Key1, Key2, Key3 } // Define key types here, add more as needed

public class KeyPickup : MonoBehaviour
{
    public static HashSet<KeyType> collectedKeys = new HashSet<KeyType>();
    [SerializeField] KeyType keyType;
    bool canPick = false;

    void Update()
    {
        if (canPick && Input.GetKeyDown(KeyCode.E))
        {
            collectedKeys.Add(keyType);
            Destroy(gameObject);
            // clear pickup UI immediately after picking up
            UIController.actionText = "";
            UIController.commandText = "";
            UIController.uiActive = false;
        }
    }

    void OnMouseOver()
    {
        if (PlayerCasting.distanceFromTarget < 16 && !collectedKeys.Contains(keyType))
        {
            canPick = true;
            UIController.actionText = "Key";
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