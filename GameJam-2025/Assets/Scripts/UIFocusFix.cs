//using UnityEngine;
//using UnityEngine.EventSystems;
//using UnityEngine.UI;

//public class UIFocusFix : MonoBehaviour
//{
//    [Tooltip("２ページにNormalBenはじめにする NormalBtn")]
//    public Button firstButton;

//    void OnEnable()
//    {

//        EventSystem.current.SetSelectedGameObject(null);

//        EventSystem.current.SetSelectedGameObject(firstButton.gameObject);
//    }
//}
// 文件：Assets/Scripts/UIFocusFix.cs
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIFocusFix : MonoBehaviour
{
    [Tooltip("（NormalBtn）")]
    public Button firstButton;

    void OnEnable()
    {

        StartCoroutine(DelaySelect());
    }

    private System.Collections.IEnumerator DelaySelect()
    {
        yield return null;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(firstButton.gameObject);
    }
}
