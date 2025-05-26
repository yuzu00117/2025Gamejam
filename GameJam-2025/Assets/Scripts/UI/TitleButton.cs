using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleButton : MonoBehaviour
{
    [SerializeField] private UIFade fade;
    private bool isStart = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if(fade.IsEnd() && isStart) {
            SceneManager.LoadScene("Title");
            Time.timeScale = 1;
        }
    }

    public void OnClick()
    {
        if (isStart) return;

        isStart = true;
        fade.StartFade();
    }
}
