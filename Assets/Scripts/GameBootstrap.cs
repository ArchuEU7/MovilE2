using UnityEngine;

// Composition root: el único sitio que decide qué implementaciones concretas se usan.
public class GameBootstrap : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Movimiento jugador;

    private void Awake()
    {
        IScoreService puntuacion = new PlayerPrefsScoreService();
        IHapticService haptica = PlatformServiceFactory.CrearHaptica();
        ITapInput entrada = PlatformServiceFactory.CrearEntrada();

        gameManager.Inicializar(puntuacion, haptica, entrada);
        jugador.Inicializar(entrada);
    }
}