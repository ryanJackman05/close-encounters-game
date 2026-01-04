using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class CutscenePlayer : MonoBehaviour
{
    public PlayableDirector director;

    private bool played = false; // cutscenePLayer will be disabled by room manager on second load, but this is another protection against replaying
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Activate()
    {
        if (!enabled) return; // may cause issues, added to fix gem statues triggering cutscenes while component was inactive
        if (played) return;
        RoomManager.Instance.MarkCutscenePlayed(gameObject.scene.name, name);
        director.Play();
        played = true;
    }
}
