using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Music : MonoBehaviour 
{
    [SerializeField] private AudioSource audioMusic;
    public static Music instance;
    public AudioClip musicMenu;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

    }
	void Start ()
    {     
        DontDestroyOnLoad(this.gameObject);     
        PlayonMenu();
	}
    public void PlayonMenu()
    {
        audioMusic.clip = musicMenu;
        audioMusic.Play();
    }
    public void SetMusic(bool state)
    {
        if (state)
        {
            audioMusic.mute = false;
        }
        else
        {
            audioMusic.mute = true;
        }
    }
}
