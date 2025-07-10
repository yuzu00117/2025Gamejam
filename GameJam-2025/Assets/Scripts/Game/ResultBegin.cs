using UnityEngine;

public class ResultBegin : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        GameManager.instance.GameEnd();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
