using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ShowInfoMap : MonoBehaviour
{
    public static ShowInfoMap instance;
    public Image[] listBlackStar;
    public Sprite spritesYellowStar;
    public GameObject[] maps;
    public Text textLv;
    private AsyncOperation sceneLoadOperation;
    public GameObject controlGate;
    public GameObject levelManager;
    public Sprite blackStar;
    private bool click;
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }
    void Start()
    {
        click = false;
    }
    public void Check(Level level)
    {
        if (PlayerPrefs.GetInt("Star" + level.indexLV) == 1)
        {
            listBlackStar[0].sprite = spritesYellowStar;
        }
        else if (PlayerPrefs.GetInt("Star" + level.indexLV) == 2)
        {
            listBlackStar[0].sprite = spritesYellowStar;
            listBlackStar[1].sprite = spritesYellowStar;
        }
        else if (PlayerPrefs.GetInt("Star" + level.indexLV) == 3)
        {
            listBlackStar[0].sprite = spritesYellowStar;
            listBlackStar[1].sprite = spritesYellowStar;
            listBlackStar[2].sprite = spritesYellowStar;
        }
        else
        {
            listBlackStar[0].sprite = blackStar;
            listBlackStar[1].sprite = blackStar;
            listBlackStar[2].sprite = blackStar;
        }
        maps[level.indexLV - 1].SetActive(true);
        foreach (GameObject map in maps)
        {
            if (map != maps[level.indexLV - 1])
            {
                map.SetActive(false);
            }
        }
        textLv.text = "Level " + level.indexLV;
    }

    public void Exit()
    {
        levelManager.SetActive(true);
        gameObject.SetActive(false);
    }
    public void Battle()
    {
        StartCoroutine(LoadScene());
    }
    private IEnumerator LoadScene()
    {
        if (click == true) yield break;
        sceneLoadOperation = SceneManager.LoadSceneAsync(Constant.GAMEPLAY_SCENE);
        sceneLoadOperation.allowSceneActivation = false;
        click = true;
        controlGate.GetComponent<Animator>().SetInteger("Change", 2);
        yield return new WaitForSeconds(1f);
        click = false;
        sceneLoadOperation.allowSceneActivation = true;
    }
}
