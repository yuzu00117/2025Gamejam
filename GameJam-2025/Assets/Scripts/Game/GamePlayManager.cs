using UnityEngine;

public class GamePlayManager : MonoBehaviour
{
    static public GamePlayManager instance { private set; get; }
    [SerializeField] private Transform player;

    private void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public Transform GetPlayer()
    {
        return player;
    }
}
