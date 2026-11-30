using UnityEngine;

// En el editor no se puede vibrar, asi que solo sacamos un mensaje
public class EditorHapticService : IHapticService
{
    public void VibrarImpacto()
    {
        Debug.Log("Vibracion (editor)");
    }
}
