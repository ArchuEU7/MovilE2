using UnityEngine;

// Crea los servicios al arrancar la escena y se los pasa a quien los necesita.
// Es el unico sitio donde se eligen las clases concretas.
public class GameBootstrap : MonoBehaviour
{
    public GameManager gameManager;
    public Movimiento jugador;

    private void Awake()
    {
        IScoreService puntuacion = new PlayerPrefsScoreService();
        IHapticService haptica = PlatformServiceFactory.CrearHaptica();
        ITapInput entrada = PlatformServiceFactory.CrearEntrada();

        gameManager.Inicializar(puntuacion, haptica, entrada);
        jugador.Inicializar(entrada);
    }
}
