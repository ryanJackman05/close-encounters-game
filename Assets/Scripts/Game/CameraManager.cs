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
    void Start()
    {
        instance = this;
        mainCam = Camera.main.GetComponent<CinemachineBrain>();
        doorAnchor = GameObject.Find("DoorAnchor").transform;
        playableDirector = GameObject.Find("Transition Zone").GetComponent<PlayableDirector>();
    }

    // Update is called once per frame
    void Update()
    {
        if (blackOut.color.a < fadeOpacity && fadeOpacity>0)
        {
            blackOut.color += new Color(0,0,0,1f/128);
            Debug.Log(blackOut.color.a);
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
        fadeOpacity = 1;
        yield return new WaitUntil(() => blackOut.color.a >= 1);
        door.transform.SetPositionAndRotation(doorAnchor.position, doorAnchor.rotation); // move door to the animation box
        playableDirector.Play();
        //SwitchCamera(cameraPositions[0]); // position 0 should be the door transition box
        fadeOpacity = 0;
        yield return new WaitUntil(() => blackOut.color.a <= 0f); // start animation slightly early
        door.DoorAnimation();
        yield return new WaitUntil(() => (mainCam.transform.position - door.transform.position).magnitude < 1);
        fadeOpacity = 1;
        yield return new WaitUntil(() => SceneManager.GetSceneByName(door.scene).isLoaded);
        fadeOpacity = 0;
    }

    public void SwitchRoom()
    {
        playableDirector.Play();
    }
    IEnumerator Fade(int opacity)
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
