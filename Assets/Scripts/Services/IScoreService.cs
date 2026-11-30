public interface IScoreService
{
    int ObtenerRecord();
    bool GuardarSiEsRecord(int puntuacion);   // devuelve true si era un récord nuevo
}