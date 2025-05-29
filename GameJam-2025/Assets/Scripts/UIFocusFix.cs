using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIFocusFix : MonoBehaviour
{
    [Tooltip("２ページにNormalBenはじめにする NormalBtn")]
    public Button firstButton;

    void OnEnable()
    {
        
        EventSystem.current.SetSelectedGameObject(null);
        
        EventSystem.current.SetSelectedGameObject(firstButton.gameObject);
    }
}
