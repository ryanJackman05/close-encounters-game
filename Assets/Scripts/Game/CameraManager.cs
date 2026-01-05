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

    private float fadeOpacity = 0; // 0-1

    public bool faded = false;
    // Start is called before the first frame update
    void Awake()
    {
        print(name+" says: "+(instance!=null? "old instance = "+instance.name:"no instance"));
        if (instance != null)
        {
            // if an instance is already running, disable this CM's camera, so as to not disrupt the cutscene
            mainCam.gameObject.SetActive(false);
            // camera will be reenabled when SwitchToNextScene is called by previous CM
        }
        instance = this;
        print("new instance = "+instance.name);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SwitchCamera(Transform camTransform)
    {
        cameraPos.transform.SetPositionAndRotation(camTransform.position, camTransform.rotation);
    }

    public IEnumerator SwitchRoom(Door door)
    {
        Blackout.Instance.FadeOut();
        yield return new WaitUntil(() => Blackout.Instance.isBlack());
        SceneManager.LoadSceneAsync(door.scene, LoadSceneMode.Additive);
        door.transform.SetPositionAndRotation(doorAnchor.position, doorAnchor.rotation); // move door to the animation box
        playableDirector.Play(); // play transition cutscene
        //SwitchCamera(cameraPositions[0]); // position 0 should be the door transition box
        Blackout.Instance.FadeIn();
        door.DoorAnimation(); // play door's opening animation
        yield return new WaitUntil(() => (mainCam.transform.position - door.transform.position).magnitude < 1);
        Blackout.Instance.FadeOut();
        yield return new WaitUntil(() => SceneManager.GetSceneByName(door.scene).isLoaded); // todo: scene might not load until after cutscene is over. Needs to be adapted.
        //Blackout.Instance.SetFadeOut();
        yield return new WaitUntil(() => playableDirector.time == 0); // resets to 0 when complete, not 1
        foreach (Door _door in GameObject.FindObjectsByType<Door>(FindObjectsSortMode.None))
        {
            if (_door.gameObject.scene == SceneManager.GetSceneByName(door.scene) &&
                _door.doorIndex == door.nextDoorIndex) // Find next door
            {
                _door.Unlock(); // unlock the other side of the door, just in case
                GameManager.player.SetPos(_door.transform.position - _door.transform.forward); // doors face INTO the wall, so place player behind door
                GameManager.player.SetRot(_door.transform.eulerAngles.y - 180); // face opposite from door
                SwitchToNextScene(); // hand over CameraManager variables
                SceneManager.UnloadSceneAsync(gameObject.scene, UnloadSceneOptions.None); // find the scene we're coming from, unload it and this object with it
                break;
                //GameManager.player.transform.SetPositionAndRotation(_door.transform.position - _door.transform.forward, _door.transform.rotation * Quaternion.Euler(0,180,0));
            }
        }
    }
    public void SwitchRoom()
    {
        playableDirector.Play();
    }

    void SwitchToNextScene() // give control of main camera and virtual camera to new CameraManager, which will automatically be made instance
    {
        mainCam.gameObject.SetActive(false); // disable own mainCam
        instance.mainCam.gameObject.SetActive(true); // enable instance's mainCam
        Blackout.Instance.FadeIn();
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
