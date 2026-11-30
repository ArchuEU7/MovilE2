#if UNITY_IOS
using UnityEngine;

// iOS: vibración estándar del sistema (sin control de duración).
public class IOSHapticService : IHapticService
{
    public void VibrarImpacto()
    {
        Handheld.Vibrate();
    }
}
#endif