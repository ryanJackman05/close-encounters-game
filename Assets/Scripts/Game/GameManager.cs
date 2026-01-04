using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static PlayerController player;
    public static GameManager instance;
    public CameraManager cameraManager;
    
    bool isPaused = false;
    // Start is called before the first frame update
    void Awake()
    {
        // Removing extra EventSystems
        EventSystem[] es = FindObjectsOfType<EventSystem>();
        foreach (EventSystem e in es)
            if(e != EventSystem.current) Destroy(e.gameObject);
        
        if (instance != null && instance != this)
        {
            instance.cameraManager = this.cameraManager;
            Destroy(gameObject); // destroy if new manager
            return;
        }
        // \/\/\/ The rest of this code will only ever be called by the first manager   
        instance = this;
        DontDestroyOnLoad(gameObject);
        player = GameObject.Find("Player").GetComponent<PlayerController>();
        DontDestroyOnLoad(player.gameObject);
        DontDestroyOnLoad(EventSystem.current);
    }

    public void EnterDoor(Door door)
    {
        //cameraManager.SwitchRoom();
        print(CameraManager.instance.GetInstanceID());
        print(cameraManager.GetInstanceID());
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
