using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class TurnOnMusic : MonoBehaviour
{
    [SerializeField] private Sprite musicUiOn;
    [SerializeField] private Sprite musicUiOff;
    [SerializeField] private Image musicImage;

    public void ChangeMusicUi()
    {
        SoundTower.instance.Click();
        bool newState = !SaveSound.instance.IsMusicState();
        Debug.Log(newState);
        Music.instance.SetMusic(newState);
        musicImage.sprite = newState ? musicUiOn : musicUiOff;
        SaveSound.instance.SaveMusicState(newState);
    }
}
