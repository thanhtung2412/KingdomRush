using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveSound : MonoBehaviour
{
    public static SaveSound instance;
    private void Awake()
    {
        instance = this;
        DontDestroyOnLoad(gameObject);
    }
  
    public void SaveSoundState(bool state)
    {
        PlayerPrefs.SetInt(Constant.SOUND_KEY, state ? 1 : 0);
        PlayerPrefs.Save();
    }
    public bool IsSoundState()
    {
        return PlayerPrefs.GetInt(Constant.SOUND_KEY, 1) == 1;
    }
    public void SaveMusicState(bool state)
    {
        PlayerPrefs.SetInt(Constant.MUSIC_KEY, state ? 1 : 0);
        PlayerPrefs.Save();
    }
    public bool IsMusicState()
    {
        return PlayerPrefs.GetInt(Constant.MUSIC_KEY, 1) == 1;
    }
}
