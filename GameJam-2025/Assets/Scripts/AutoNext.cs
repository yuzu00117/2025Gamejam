using UnityEngine;
using UnityEngine.SceneManagement;

public class AutoNext : MonoBehaviour
{
    void Start()
    {
  
        Invoke(nameof(LoadGame), 2f);
    }

    void LoadGame() => SceneManager.LoadScene("Ryuu1");  
}
