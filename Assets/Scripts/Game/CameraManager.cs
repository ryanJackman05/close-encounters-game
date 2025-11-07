using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CameraManager : MonoBehaviour
{
    public static CameraManager instance;
    public Transform[] cameraPositions;
    public Transform doorAnchor;
    public CinemachineVirtualCamera cameraPos;
    public CinemachineBrain mainCam;
    public PlayableDirector playableDirector;
	public Image blackOut;

    private float fadeOpacity = 0; // 0-1

    public bool faded = false;
    // Start is called before the first frame update
    void Awake()
    {
        if(instance != null) mainCam.gameObject.SetActive(false);
        instance = this;
        if(blackOut!=null)DontDestroyOnLoad(blackOut.transform.root.gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        if (blackOut.color.a < fadeOpacity && fadeOpacity>0)
        {
            blackOut.color += new Color(0,0,0,1f/128);
            if (blackOut.color.a >= fadeOpacity)
            {
                faded = true;
            }
        }
        if (blackOut.color.a > fadeOpacity && fadeOpacity<1)
        {
            blackOut.color += new Color(0,0,0,-1f/128);
            if (blackOut.color.a <= fadeOpacity)
            {
                faded = false;
            }
        }
    }

    void SwitchCamera(Transform camTransform)
    {
        cameraPos.transform.SetPositionAndRotation(camTransform.position, camTransform.rotation);
    }

    public IEnumerator SwitchRoom(Door door)
    {
        print(name);
        fadeOpacity = 1;
        yield return new WaitUntil(() => blackOut.color.a >= 1);
        SceneManager.LoadSceneAsync(door.scene, LoadSceneMode.Additive);
        door.transform.SetPositionAndRotation(doorAnchor.position, doorAnchor.rotation); // move door to the animation box
        playableDirector.Play();
        //SwitchCamera(cameraPositions[0]); // position 0 should be the door transition box
        fadeOpacity = 0;
        yield return new WaitUntil(() => blackOut.color.a <= 0.5f); // start animation slightly early
        door.DoorAnimation();
        yield return new WaitUntil(() => (mainCam.transform.position - door.transform.position).magnitude < 1);
        fadeOpacity = 1;
        yield return new WaitUntil(() => SceneManager.GetSceneByName(door.scene).isLoaded && playableDirector.time == 0);
        foreach (Door _door in GameObject.FindObjectsByType<Door>(FindObjectsSortMode.None))
        {
            if (_door.gameObject.scene == SceneManager.GetSceneByName(door.scene) &&
                _door.doorIndex == door.nextDoorIndex) // Find next door
            {
                GameManager.player.SetPos(_door.transform.position - _door.transform.forward);
                SwitchToNextScene();
                SceneManager.UnloadSceneAsync(_door.scene, UnloadSceneOptions.None); // find the scene we're coming from, unload it
                break;
                //GameManager.player.transform.SetPositionAndRotation(_door.transform.position - _door.transform.forward, _door.transform.rotation * Quaternion.Euler(0,180,0));
            }
        }
    }
    public void SwitchRoom()
    {
        playableDirector.Play();
    }

    void SwitchToNextScene() // give control of main camera and virtual camera to new CameraManager
    {
        mainCam.gameObject.SetActive(false);
        instance.mainCam.gameObject.SetActive(true);
        instance.blackOut = this.blackOut;
        instance.Fade(0);
        //CameraManager.instance.mainCam.GetComponent<Camera>().enabled = true; // main camera starts off disabled, switch on
    }
    /*IEnumerator Fade(int opacity)
    {
        while (blackOut.color.a < opacity)
        {
            yield return new WaitForSecondsRealtime(1f / 128f);
            blackOut.color += new Color(0,0,0,1f/128);
            Debug.Log(blackOut.color.a);
            if (blackOut.color.a >= opacity)
            {
                faded = true;
                yield break;
            }
        }
        while (blackOut.color.a > opacity)
        {
            yield return new WaitForSecondsRealtime(1f / 128f);
            blackOut.color += new Color(0,0,0,-1f/128);
            if (blackOut.color.a <= opacity)
            {
                faded = false;
                yield break;
            }
        }
    }*/

    public void Fade(int opacity)
    {
        fadeOpacity = opacity;
    }
    void Activate(string name)
    {
        int i = int.Parse(name);
        if (cameraPositions[i] != null)
        {
            SwitchCamera(cameraPositions[i]);
        }
    }
}
