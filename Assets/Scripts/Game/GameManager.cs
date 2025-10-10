using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static PlayerController player;
    public static GameManager instance;
    CameraManager cameraManager;
    public Canvas camCanvas;
    // Start is called before the first frame update
    void Awake()
    {
        instance = this;
        camCanvas = Camera.main.GetComponentInChildren<Canvas>();
        player = GameObject.Find("Player").GetComponent<PlayerController>();
        cameraManager = GameObject.Find("Camera Manager").GetComponent<CameraManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void EnterDoor(Door door)
    {
        Debug.Log(door.name);
        //cameraManager.SwitchRoom();
        SceneManager.LoadScene(door.scene, LoadSceneMode.Additive);
        StartCoroutine(cameraManager.SwitchRoom(door));
    }
}
