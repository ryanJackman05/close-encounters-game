using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;
    public List<AudioClip> sounds;
    List<AudioSource> sources;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    private void Awake()
    {
        // Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        // this is singleton
        sources = new List<AudioSource>();
        foreach (AudioClip ac in sounds)
        {
            AudioSource s = gameObject.AddComponent<AudioSource>();
            s.clip = ac;
            s.playOnAwake = false;
            s.loop = false;
            sources.Add(s);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlaySound(string soundName)
    {
        foreach (AudioSource s in sources)
        {
            if (s.clip.name == soundName)
            {
                s.Play();
            }
        }
    }
}
