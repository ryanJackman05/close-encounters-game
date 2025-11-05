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
    
    bool isPaused = false;
    // Start is called before the first frame update
    void Awake()
    {
        instance = this;
        camCanvas = Camera.main.GetComponentInChildren<Canvas>();
        player = GameObject.Find("Player").GetComponent<PlayerController>();
        cameraManager = GameObject.Find("Camera Manager").GetComponent<CameraManager>();
        DontDestroyOnLoad(player.gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void EnterDoor(Door door)
    {
        //cameraManager.SwitchRoom();
        StartCoroutine(cameraManager.SwitchRoom(door));
    }

    public void SetPause(bool paused)
    {
        Time.timeScale = paused ? 0 : 1;
    }

    public void Debug()
    {
        print("DEBUG");
    }
}
