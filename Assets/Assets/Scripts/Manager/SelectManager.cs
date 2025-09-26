using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SelectManager : MonoBehaviour
{
    [SerializeField] private GameObject upgradePanel;
    [SerializeField] private GameObject heroShopPanel;   
    [SerializeField] private GameObject levelManager;
    [SerializeField] private Animator controlGate;
    void Start()
    {
        controlGate.SetInteger("Change", 1);
    }
    public void LoadMenu()
    {
        SceneManager.LoadScene(Constant.MAIN_MENU_SCENCE);
    }
    public void ShowUpgrade()
    {
        upgradePanel?.SetActive(true);
        levelManager?.SetActive(false);
    }
    public void HideUpgrade()
    {
        upgradePanel?.SetActive(false);
        levelManager?.SetActive(true);
    }
    public void ShowShopHero()
    {
        heroShopPanel?.SetActive(true);
        levelManager?.SetActive(false);
    }
    public void HideShopHero()
    {
        heroShopPanel?.SetActive(false);
        levelManager?.SetActive(true);
    }
}
