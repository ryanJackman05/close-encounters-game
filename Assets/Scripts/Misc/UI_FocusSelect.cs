using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_FocusSelect : MonoBehaviour
{
    // a unity support forum solution to the mouse interrupting selection.
    // https://discussions.unity.com/t/ui-4-6-disable-mouse-from-stealing-focus/135701/5
    // Start is called before the first frame update
    GameObject lastselect;
    void Start()
    {
        lastselect = new GameObject();
    }
    // Update is called once per frame
    void Update () {         
        if (EventSystem.current.currentSelectedGameObject == null)
        {
            EventSystem.current.SetSelectedGameObject(lastselect);
        }
        else
        {
            lastselect = EventSystem.current.currentSelectedGameObject;
        }
    }
}
