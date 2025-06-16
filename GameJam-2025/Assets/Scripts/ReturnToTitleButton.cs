using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnToTitleButton : MonoBehaviour
{
  
    [SerializeField] private string _titleSceneName = "Game";

    public void OnClick_ReturnToTitle()
    {
       
        if (string.IsNullOrEmpty(_titleSceneName))
        {
            Debug.LogWarning("指定するところのシーンに戻れませんでした！");
            return;
        }

        SceneManager.LoadScene(_titleSceneName);
    }
}
