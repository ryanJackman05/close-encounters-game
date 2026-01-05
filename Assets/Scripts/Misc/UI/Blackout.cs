using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Blackout : MonoBehaviour
{
    public static Blackout Instance;
    [SerializeField] Image blackOut;
    public float fadeTime; // time in seconds for fade to complete

    private float fadeOpacity, currentOpacity;

    private bool faded;
    // Start is called before the first frame update
    void Awake()
    {
        // Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        if (blackOut.color.a < fadeOpacity && fadeOpacity>0) // Black ON
        {
            blackOut.color += new Color(0,0,0,1f/128);
            if (blackOut.color.a >= fadeOpacity)
            {
                faded = true;
            }
        }
        if (blackOut.color.a > fadeOpacity && fadeOpacity<1) // Black OFF
        {
            blackOut.color += new Color(0,0,0,-1f/128);
            if (blackOut.color.a <= fadeOpacity)
            {
                faded = false;
            }
        }
    }

    public void FadeOut() // Black Screen ON
    {
        fadeOpacity = 1;
    }
    public void FadeIn() // Black Screen OFF
    {
        fadeOpacity = 0;
    }

    public void SetFadeOut() // Black Screen ON
    {
        blackOut.color = new Color(0,0,0,1);
    }
    public void SetFadeIn() // Black Screen OFF
    {
        blackOut.color = new Color(0,0,0,0);
    }
    
    public bool isBlack()
    {
        return blackOut.color.a >= 1;
    }
    public bool isOff()
    {
        return blackOut.color.a <= 0;
    }
}
