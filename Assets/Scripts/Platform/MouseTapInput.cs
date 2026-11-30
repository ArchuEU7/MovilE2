using UnityEngine;
using UnityEngine.EventSystems;

public class MouseTapInput : ITapInput
{
    public bool HaTocado()
    {
        bool pulsado = Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space);
        bool sobreUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        return pulsado && !sobreUI;
    }
}