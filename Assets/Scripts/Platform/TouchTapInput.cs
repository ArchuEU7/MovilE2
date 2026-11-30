using UnityEngine;
using UnityEngine.EventSystems;

public class TouchTapInput : ITapInput
{
    public bool HaTocado()
    {
        for (int i = 0; i < Input.touchCount; i++)
        {
            if (Input.GetTouch(i).phase == TouchPhase.Began && !SobreUI())
                return true;
        }
        return false;
    }

    private static bool SobreUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
}