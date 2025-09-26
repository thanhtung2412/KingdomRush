using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GamePlayManager : MonoBehaviour
{
    [SerializeField] private Animator controlGate;
    private AsyncOperation sceneLoadOperation;
    private bool click;
    private void Start()
    {
        click = false;
        controlGate.SetInteger("Change", 1);
    }
    public void RestartGame()
    {
        Time.timeScale = 1;
        StartCoroutine(Restart());
    }
    private IEnumerator Restart()
    {
        controlGate.SetInteger("Change", 2);
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void SelectLV()
    {
        Time.timeScale = 1;
        StartCoroutine(LoadSceneSelect());
    }
    private IEnumerator LoadSceneSelect()
    {
        if (click) yield break;
        sceneLoadOperation = SceneManager.LoadSceneAsync(Constant.SELECT_SCENE);
        sceneLoadOperation.allowSceneActivation = false;
        click = true;
        controlGate.SetInteger("Change", 2);
        yield return new WaitForSeconds(1f);
        click = false;
        sceneLoadOperation.allowSceneActivation = true;
    }
}
