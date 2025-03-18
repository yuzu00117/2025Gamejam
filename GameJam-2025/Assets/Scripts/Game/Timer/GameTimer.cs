using Unity.VisualScripting;
using UnityEngine;

public class GameTimer : MonoBehaviour
{
    [SerializeField] private GameObject mainUI;
    [SerializeField] private GameObject resultUI;
    [SerializeField] private float bonusInterval = 10.0f;
    [SerializeField] private ScoreInfo scoreInfo;
    [SerializeField] private ScoreInfo test;

    public static GameTimer instance { get; private set; }

    public float timeRemaining = 60;
    public bool timerIsRunning = true;

    private float bonusTime = 0.0f;

    private void Awake()
    {
        if (instance == null) {
            instance = this;
        } else {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (instance == this) {
            instance = null;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (timerIsRunning) {
            if (timeRemaining > 0) {
                timeRemaining -= Time.deltaTime;
            } else {
                timeRemaining = 0;
                timerIsRunning = false;
                Debug.Log("Time has run out!");

                mainUI.SetActive(false);
                resultUI.SetActive(true);

                GameManager.instance.GameEnd();

                Time.timeScale = 0.0f;
            }

            bonusTime += Time.deltaTime;

            if (bonusTime >= bonusInterval) {
                bonusTime = 0.0f;
                GameManager.instance.AddScore(scoreInfo);
            }
        }

        if(Input.GetKeyDown(KeyCode.J)) {
            GameManager.instance.AddScore(test);
        }
    }
}
