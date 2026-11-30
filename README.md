# Evaluación 2

Endless runner 2D para Android hecho en Unity. Un mago corre solo por un bosque y tienes que tocar la pantalla para saltar los obstáculos. La partida acaba al chocar, y el objetivo es recorrer la mayor distancia posible y batir tu récord.

## Cómo se juega

- **Toca en cualquier parte de la pantalla** para saltar.
- La puntuación son los metros recorridos. El récord se guarda en el dispositivo.
- Al chocar, el móvil vibra y aparece la pantalla de Game Over. Un toque vuelve a empezar.
- El botón de pausa detiene la partida. Si sales de la app o te llega una notificación, el juego se pausa solo.

## Características

- Suelo y obstáculos generados de forma infinita y aleatoria.
- Fondo con parallax.
- HUD que se adapta a distintas proporciones de pantalla (16:9, 20:9, 4:3) y respeta la zona segura (notch, barra de gestos).
- Récord guardado entre partidas.
- Vibración al chocar en Android.
- 60 FPS, con modo de 30 FPS y menos decoración en móviles de gama baja.

## Requisitos

- Unity **6000.3.23f1** (Unity 6) con el módulo de Android.
- URP 2D y TextMeshPro (vienen incluidos en el proyecto).

## Abrir y probar

1. Clona el repositorio y ábrelo desde Unity Hub.
2. Abre la escena `Assets/Scenes/Menu.unity` y pulsa Play.
3. En el editor, el salto funciona con el clic izquierdo o la barra espaciadora.

## Generar el APK

1. Ve a **File > Build Profiles** y selecciona el perfil `Android_Desarrollo`.
2. Comprueba que las escenas `Menu` y `Nivel1` están en la Scene List.
3. Pulsa **Build** y elige dónde guardar el APK.
4. Instálalo en el móvil (hay que permitir la instalación de orígenes desconocidos).

Configuración del build: identificador `com.euneiz.wizardrunner`, versión 1.0.0, IL2CPP, ARM64, orientación horizontal.

## Estructura del código

```
Assets/Scripts/
├── GameBootstrap.cs        Crea los servicios y se los pasa al GameManager y al jugador
├── Gameplay/               GameManager, Movimiento, Obstaculos, GroundSpawner, SpawnerObjetos
├── Presentation/           HUDView, SafeArea, CamF, FondoScroll
├── Services/               IScoreService, PlayerPrefsScoreService, IHapticService
└── Platform/               PlatformServiceFactory, vibración y entrada para Android y editor, PerfilRendimiento
```

- **GameManager** (Singleton) lleva el estado de la partida, la puntuación, la pausa y el reinicio. Avisa de los cambios con eventos, y el HUD se suscribe a ellos.
- **Servicios con interfaz**: el GameManager usa `IScoreService`, `IHapticService` e `ITapInput` sin saber qué clase hay detrás.
- **PlatformServiceFactory** es el único sitio con `#if`: elige la implementación para Android o para el editor.

## Autor

Carlos Alejandro Archundia Alva
