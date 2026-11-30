using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum EstadoJuego { Jugando, Pausado, GameOver }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public Movimiento jugador;
    public float puntosPorMetro = 1f;
    public float esperaReinicio = 0.5f;

    public EstadoJuego Estado { get; private set; } = EstadoJuego.Jugando;
    public int Puntuacion { get; private set; }
    public int Record { get; private set; }
    public bool NuevoRecord { get; private set; }

    // La UI se suscribe a estos eventos
    public event Action<int> PuntuacionCambiada;
    public event Action<int> PartidaTerminada;
    public event Action<bool> PausaCambiada;

    private IScoreService servicioPuntuacion;
    private IHapticService haptica;
    private ITapInput entrada;

    private float xInicial;
    private float momentoGameOver;

    private void Awake()
    {
        // Solo puede haber un GameManager
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Time.timeScale = 1f;
    }

    public void Inicializar(IScoreService servicio, IHapticService haptica, ITapInput entrada)
    {
        servicioPuntuacion = servicio;
        this.haptica = haptica;
        this.entrada = entrada;
        Record = servicioPuntuacion.ObtenerRecord();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Start()
    {
        xInicial = jugador.transform.position.x;

        if (servicioPuntuacion == null)
            Debug.LogError("Falta el GameBootstrap en la escena");
    }

    private void Update()
    {
        if (Estado == EstadoJuego.Jugando)
        {
            // La puntuacion son los metros recorridos
            int nueva = Mathf.FloorToInt((jugador.transform.position.x - xInicial) * puntosPorMetro);
            if (nueva != Puntuacion)
            {
                Puntuacion = nueva;
                PuntuacionCambiada?.Invoke(Puntuacion);
            }
        }
        else if (Estado == EstadoJuego.GameOver
                 && Time.unscaledTime > momentoGameOver + esperaReinicio
                 && entrada.HaTocado())
        {
            Reiniciar();
        }
    }

    public void JugadorGolpeado()
    {
        if (Estado == EstadoJuego.GameOver) return;

        Estado = EstadoJuego.GameOver;
        momentoGameOver = Time.unscaledTime;
        jugador.Morir();
        haptica.VibrarImpacto();

        NuevoRecord = servicioPuntuacion.GuardarSiEsRecord(Puntuacion);
        if (NuevoRecord) Record = Puntuacion;

        PartidaTerminada?.Invoke(Puntuacion);
    }

    public void Pausar()
    {
        if (Estado != EstadoJuego.Jugando) return;

        Estado = EstadoJuego.Pausado;
        Time.timeScale = 0f;
        jugador.enabled = false; // para que no salte al tocar en pausa
        PausaCambiada?.Invoke(true);
    }

    public void Reanudar()
    {
        if (Estado != EstadoJuego.Pausado) return;

        Estado = EstadoJuego.Jugando;
        Time.timeScale = 1f;
        jugador.enabled = true;
        PausaCambiada?.Invoke(false);
    }

    // Se llama cuando la app pasa a segundo plano (boton de inicio, llamada...)
    private void OnApplicationPause(bool enPausa)
    {
        if (enPausa) Pausar();
    }

    // Se llama cuando algo se pone encima de la app (notificaciones, etc)
    private void OnApplicationFocus(bool tieneFoco)
    {
        if (!tieneFoco) Pausar();
    }

    public void Reiniciar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
