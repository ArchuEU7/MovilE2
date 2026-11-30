using UnityEngine;

// Editor/PC: no hay vibrador, solo lo registramos para poder comprobar que se llama.
public class EditorHapticService : IHapticService
{
    public void VibrarImpacto()
    {
        Debug.Log("[Háptica] Vibración de impacto (simulada en editor)");
    }
}