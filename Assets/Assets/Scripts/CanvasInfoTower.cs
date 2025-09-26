using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CanvasInfoTower : MonoBehaviour
{
    public static CanvasInfoTower instance;

    public GameObject archerUi;
    public TextMeshProUGUI dameArcherTxt;
    public TextMeshProUGUI speedArcherTxt;
    public TextMeshProUGUI rangeArcherTxt;

    public GameObject barrackUi;
    public Image soliderImage;
    public TextMeshProUGUI dameBarrackText;
    public TextMeshProUGUI healBarrackText;
    public TextMeshProUGUI armorBarrackText;
    public TextMeshProUGUI respanwBarrackText;

    public GameObject cannonUi;
    public TextMeshProUGUI dameCannonTxt;
    public TextMeshProUGUI speedCannonTxt;
    public TextMeshProUGUI rangeCannonTxt;

    public GameObject mageUi;
    public TextMeshProUGUI dameMageTxt;
    public TextMeshProUGUI speedMageTxt;
    public TextMeshProUGUI rangeMageTxt;
    private void Awake()
    {
        instance = this;
    }
}
