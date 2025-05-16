using UnityEngine;
using UnityEngine.UI;             
using UnityEngine.SceneManagement; 

public class GameOverManager : MonoBehaviour
{
   
    public GameObject gameOverPanel; 
    public Button retryButton;      
    public Button titleButton;       

    private void Awake()
    {
        
        gameOverPanel.SetActive(false);

      
        retryButton.onClick.AddListener(OnRetry);
        titleButton.onClick.AddListener(OnTitle);
    }

    /// <summary>
    /// 
    /// </summary>
    //public void ShowGameOver()
    //{
    //    gameOverPanel.SetActive(true);
    //    Time.timeScale = 0f;
    //}
    public void ShowGameOver()
    {
        Debug.Log("?? ShowGameOver 被?用！");
        // 抬到最前，防止被其他 UI ?住
        gameOverPanel.transform.SetAsLastSibling();
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    private void OnRetry()
    {
        Time.timeScale = 1f; 
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnTitle()
    {
        Time.timeScale = 1f;
       
        SceneManager.LoadScene("TitleScene");
    }
}
