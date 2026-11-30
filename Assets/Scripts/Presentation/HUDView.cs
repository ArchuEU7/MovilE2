using TMPro;
using UnityEngine;

public class HUDView : MonoBehaviour
{
    public TMP_Text textoPuntuacion;
    public TMP_Text textoRecord;
    public GameObject panelGameOver;
    public TMP_Text textoPuntuacionFinal;
    public GameObject panelPausa;
    public GameObject botonPausa;
    public TMP_Text textoVersion;

    private void Start()
    {
        panelGameOver.SetActive(false);
        panelPausa.SetActive(false);
        MostrarPuntuacion(0);
        MostrarRecord(GameManager.Instance.Record);
        textoVersion.text = "v" + Application.version + " - Alejandro Archundia";

        GameManager.Instance.PuntuacionCambiada += MostrarPuntuacion;
        GameManager.Instance.PartidaTerminada += MostrarGameOver;
        GameManager.Instance.PausaCambiada += MostrarPausa;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.PuntuacionCambiada -= MostrarPuntuacion;
        GameManager.Instance.PartidaTerminada -= MostrarGameOver;
        GameManager.Instance.PausaCambiada -= MostrarPausa;
    }

    // Botones
    public void PulsarPausa()
    {
        GameManager.Instance.Pausar();
    }

    public void PulsarContinuar()
    {
        GameManager.Instance.Reanudar();
    }

    private void MostrarPuntuacion(int puntos)
    {
        textoPuntuacion.text = puntos + " m";
    }

    private void MostrarRecord(int record)
    {
        textoRecord.text = "Récord: " + record + " m";
    }

    private void MostrarPausa(bool enPausa)
    {
        panelPausa.SetActive(enPausa);
        botonPausa.SetActive(!enPausa);
    }

    private void MostrarGameOver(int puntosFinales)
    {
        if (GameManager.Instance.NuevoRecord)
            textoPuntuacionFinal.text = "¡Nuevo récord! " + puntosFinales + " m";
        else
            textoPuntuacionFinal.text = "Distancia: " + puntosFinales + " m";

        MostrarRecord(GameManager.Instance.Record);
        botonPausa.SetActive(false);
        panelGameOver.SetActive(true);
    }
}
