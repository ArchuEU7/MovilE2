using UnityEngine;

public class PerfilRendimiento : MonoBehaviour
{
    public int fpsObjetivo = 60;
    public int fpsGamaBaja = 30;
    public int memoriaGamaBajaMB = 3000;
    public GameObject[] escalables; // cosas decorativas que se quitan en moviles flojos

    public static bool EsGamaBaja { get; private set; }

    private void Awake()
    {
        EsGamaBaja = SystemInfo.systemMemorySize < memoriaGamaBajaMB;

        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = EsGamaBaja ? fpsGamaBaja : fpsObjetivo;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        if (EsGamaBaja)
        {
            foreach (GameObject go in escalables)
            {
                if (go != null) go.SetActive(false);
            }
        }

        Debug.Log("RAM: " + SystemInfo.systemMemorySize + " MB, gama baja: " + EsGamaBaja +
                  ", FPS: " + Application.targetFrameRate);
    }
}
