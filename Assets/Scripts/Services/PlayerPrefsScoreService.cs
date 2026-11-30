using UnityEngine;

public class PlayerPrefsScoreService : IScoreService
{
    private const string Clave = "record_distancia";

    public int ObtenerRecord()
    {
        return PlayerPrefs.GetInt(Clave, 0);
    }

    public bool GuardarSiEsRecord(int puntuacion)
    {
        if (puntuacion <= ObtenerRecord()) return false;

        PlayerPrefs.SetInt(Clave, puntuacion);
        PlayerPrefs.Save(); // guardar ya por si el movil cierra la app
        return true;
    }
}
