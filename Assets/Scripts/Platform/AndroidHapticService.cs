#if UNITY_ANDROID
using UnityEngine;

// Android: accedemos al servicio nativo "vibrator" para controlar la duración.
public class AndroidHapticService : IHapticService
{
    private const long DuracionMs = 80;
    private readonly AndroidJavaObject vibrador;

    public AndroidHapticService()
    {
        try
        {
            using var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var actividad = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
            vibrador = actividad.Call<AndroidJavaObject>("getSystemService", "vibrator");
        }
        catch
        {
            vibrador = null;
        }
    }

    public void VibrarImpacto()
    {
        if (vibrador != null)
            vibrador.Call("vibrate", DuracionMs);
        else
            Handheld.Vibrate();
    }
}
#endif