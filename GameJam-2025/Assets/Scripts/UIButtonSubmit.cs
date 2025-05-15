using UnityEngine;
using UnityEngine.EventSystems;

public class UIButtonSubmit : MonoBehaviour
{
    /// <summary>
    /// 
    /// </summary>
    public void SubmitCurrent()
    {
        // 
        GameObject sel = EventSystem.current.currentSelectedGameObject;
        if (sel == null) return;                     

      
        var btn = sel.GetComponent<UnityEngine.UI.Button>();
        btn?.onClick.Invoke();
    }
}
