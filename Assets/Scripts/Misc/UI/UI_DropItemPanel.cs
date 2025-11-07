using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_DropItemPanel : MonoBehaviour
{
    [SerializeField] Button acceptButton, declineButton; // buttons
    // Start is called before the first frame update
    public void Open()
    {
        EventSystem.current.SetSelectedGameObject(declineButton.gameObject);
    }
}
