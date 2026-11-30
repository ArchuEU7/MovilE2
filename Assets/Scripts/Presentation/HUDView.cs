using TMPro;
using UnityEngine;

public class HUDView : MonoBehaviour
{
    [SerializeField] private TMP_Text textoPuntuacion;
    [SerializeField] private GameObject panelGameOver;
    [SerializeField] private TMP_Text textoPuntuacionFinal; 
    [SerializeField] private TMP_Text textoRecord;   // añádelo junto a los otros campos
    [SerializeField] private GameObject panelPausa;
    [SerializeField] private GameObject botonPausa; 

    private void Start()
    {
        panelGameOver.SetActive(false);
        panelPausa.SetActive(false);
        MostrarPuntuacion(0);
        MostrarRecord(GameManager.Instance.Record);

        GameManager.Instance.PuntuacionCambiada += MostrarPuntuacion;
        GameManager.Instance.PartidaTerminada += MostrarGameOver;
        GameManager.Instance.PausaCambiada += MostrarPausa;
    }

    private void MostrarRecord(int record)
    {
        textoRecord.text = $"Récord: {record} m";
    }


    private void OnDestroy()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.PuntuacionCambiada -= MostrarPuntuacion;
        GameManager.Instance.PartidaTerminada -= MostrarGameOver;
        GameManager.Instance.PausaCambiada -= MostrarPausa;
    }

    private void MostrarPuntuacion(int puntos)
    {
        textoPuntuacion.text = $"{puntos} m";
    }

    private void MostrarGameOver(int puntosFinales)
    {
        textoPuntuacionFinal.text = GameManager.Instance.NuevoRecord
            ? $"¡Nuevo récord! {puntosFinales} m"
            : $"Distancia: {puntosFinales} m";

        MostrarRecord(GameManager.Instance.Record);
        botonPausa.SetActive(false);   // en Game Over no tiene sentido pausar
        panelGameOver.SetActive(true);
    }
    // Llamados desde el OnClick de los botones
    public void PulsarPausa()
    {
        GameManager.Instance.Pausar();
    }

    public void PulsarContinuar()
    {
        GameManager.Instance.Reanudar();
    }

    private void MostrarPausa(bool enPausa)
    {
        panelPausa.SetActive(enPausa);
        botonPausa.SetActive(!enPausa);
    }



}