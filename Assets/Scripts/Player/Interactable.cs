using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Interactable : MonoBehaviour
{
    public enum Type
    {
        Interact,
        Item
    }
    public Type type;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Interact()
    {
        switch (type)
        {
            case Type.Interact:
                Debug.Log(gameObject.name);
                break;
            case Type.Item:
                Debug.Log(gameObject.name+" pickup");
                break;
        }
    }
}
