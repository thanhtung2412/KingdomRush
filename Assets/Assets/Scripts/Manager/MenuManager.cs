using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class MenuManager : MonoBehaviour
{
    private AsyncOperation sceneLoadOperation;
    private bool click;
    void Start()
    {
        click = false;
    }
    public void SelectLV()
    {       
        StartCoroutine(LoadSceneSelect());
    }
    private IEnumerator LoadSceneSelect()
    {       
        if(click) yield break;
        sceneLoadOperation = SceneManager.LoadSceneAsync(Constant.SELECT_SCENE);
        sceneLoadOperation.allowSceneActivation = false;
        click = true;     
        yield return new WaitForSeconds(1f);
        click = false;
        sceneLoadOperation.allowSceneActivation = true;
      
    }
}
