using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuUI : MonoBehaviour
{
    [Header("Panels")]
    public GameObject titleP;
    public GameObject modeP;
    public GameObject diffP;

    
    private void Start() => Show(titleP);

    //void Show(GameObject p)
    //{
    //    if (titleP) titleP.SetActive(false);
    //    if (modeP) modeP.SetActive(false);


    //    if (diffP != null)
    //        diffP.SetActive(false);

    //    p.SetActive(true);
    //}
    void Show(GameObject p)
    {
        if (titleP) titleP.SetActive(false);
        if (modeP) modeP.SetActive(false);   
        if (diffP) diffP.SetActive(false);
        
        p.SetActive(true);
    }



    public void ShowModeSelect() => Show(modeP);
    public void BackToTitle() => Show(titleP);


    public void ChooseNormal()
    {
        GameSettings.Mode = GameMode.Normal;
        Show(diffP);                
    }

    //public void ChooseEndless()
    //{
    //    GameSettings.Mode = GameMode.Endless;
    //    SceneManager.LoadScene("EndlessScreen");
    //}


    public void ChooseEndless()
    {
       
        GameSettings.Mode = GameMode.Endless;
        GameManager.instance.GameStart();
        //SceneManager.LoadScene("EndlessScreen");
        //SceneManager.LoadScene("EndlessScreen", LoadSceneMode.Single);
        SceneManager.LoadScene("Stage1", LoadSceneMode.Single);

        // Invoke(nameof(LoadGameScene), 2f);
    }


    public void ChooseDifficulty(int d)
    {
        GameSettings.Diff = (Difficulty)d;   
        LoadGameScene();
    }

    //public void LoadGameScene()
    //{
    //    SceneManager.LoadScene("Ryuu"); 
    //}

    void LoadGameScene()
    {
        Debug.Log("Loading Game Scene with Difficulty: " + GameSettings.Diff);
        GameManager.instance.GameStart();
        SceneManager.LoadScene("Stage1", LoadSceneMode.Single);
    }

}
