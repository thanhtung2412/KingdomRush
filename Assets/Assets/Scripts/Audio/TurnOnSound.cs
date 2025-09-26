using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class TurnOnSound : MonoBehaviour
{
    [SerializeField] private Sprite soundUiOn;
    [SerializeField] private Sprite soundUiOff;
    [SerializeField] private Image soundImage;

    public void ChangeSoundUi()
    {
        SoundTower.instance.Click();
        bool newState = !SaveSound.instance.IsSoundState();
        SoundTower.instance.SetSound(newState);
        SoundEnemy.instance.SetSound(newState);
        soundImage.sprite = newState ? soundUiOn : soundUiOff;
        SaveSound.instance.SaveSoundState(newState);
    }

}
