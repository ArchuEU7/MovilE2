public interface IScoreService
{
    int ObtenerRecord();
    bool GuardarSiEsRecord(int puntuacion); // true si ha sido un record nuevo
}
