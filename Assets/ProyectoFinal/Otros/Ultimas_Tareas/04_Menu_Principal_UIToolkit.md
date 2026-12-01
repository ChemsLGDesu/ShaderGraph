# Tarea 04: Menú Principal con UI Toolkit sobre la Escena 3D en Vivo

## Contexto y Reglas Estrictas
- Trabaja dentro de `Assets/ProyectoFinal/` en la escena actual `ProyectoFinal_ShaderGraph.unity`.
- **NO** modifiques ni recrees `SG_Water`, `Water.mat`, `SG_ArenaTerreno`, `SG_CausticsProjector`, `VFX_BoatWake` ni los prefabs del entorno.
- Usa **UI Toolkit** (`UnityEngine.UIElements`, archivos `.uxml` y `.uss` + `UIDocument`) y **New Input System** (`UnityEngine.InputSystem`). Prohibido usar Canvas/uGUI o `UnityEngine.Input`.
- Aplica arquitectura modular en C#: métodos auxiliares cortos, sin cadenas largas de `if/else` ni lógica pesada en `Update()`.

## Instrucciones para Unity MCP

### 1. Cámara Panorámica de Fondo del Menú (`MainMenuCamera`)
- Crea una cámara en la escena llamada `MainMenuCamera` (con `AudioListener` desactivado para evitar duplicados con `Main Camera`) ubicada en una vista panorámica elevada sobre la bahía derecha (mirando hacia el muelle, las casitas de colores, la playa, el agua con espuma y el `JetBoat` navegando de fondo, similar a un plano general de la caleta).
- Añade un componente ligero `MenuCameraSway.cs` (`Assets/ProyectoFinal/Scripts/UI/MenuCameraSway.cs`) que aplique un movimiento orbital/respiración muy sutil y lento (`amplitude ~ 0.35f`, `speed ~ 0.25f`) mientras el menú principal esté activo, dejando que el agua, las cáusticas, el barco y el VFX Graph sigan animándose en tiempo real de fondo.
- Al iniciar en **Play**, `MainMenuCamera` debe estar activa y `CapsuleWalkerController` (en `PlayerCapsuleExplorer`) debe iniciar deshabilitado para que el jugador no se mueva mientras navega el menú.

### 2. Interfaz en UI Toolkit (`Assets/ProyectoFinal/UI/`)
Crea los siguientes archivos limpios y bien estilizados (estética moderna costera/semi-transparente con desenfoque/glassmorphism oscuro suave a la izquierda o centro-izquierda para dejar lucir el paisaje marino a la derecha):
- **`MainMenu.uxml`:**
  - Contenedor raíz a pantalla completa (`100%` width/height, `picking-mode: Ignore` en áreas vacías).
  - **Panel Principal (`MainPanel`):**
    - Título del proyecto (`ProyectoFinal_ShaderGraph` / `Isla Tropical`) y subtítulo breve.
    - Botón **`Jugar`** (`btn-jugar`)
    - Botón **`Opciones`** (`btn-opciones`)
    - Botón **`Salir`** (`btn-salir`)
  - **Panel de Opciones (`OptionsPanel`, oculto inicialmente con `display: none`):**
    - Encabezado `Opciones de Audio`.
    - Slider **`Música`** (`slider-musica`, rango `0.00` a `1.00`, valor por defecto `0.80`) con etiqueta numérica formateada a dos decimales con punto (ej. `0.80`).
    - Slider **`Sonido`** (`slider-sonido`, rango `0.00` a `1.00`, valor por defecto `0.80`) con etiqueta numérica formateada a dos decimales con punto (ej. `0.80`).
    - Botón **`Volver`** (`btn-volver`) para regresar a `MainPanel`.
- **`MainMenu.uss`:**
  - Estilo limpio con bordes redondeados, tipografía legible, estados `:hover` y `:active` con transiciones suaves (`transition-duration: 0.15s`), colores inspirados en tonos marinos/turquesa y arena cálida, y sliders estilizados.
- **`PanelSettings` (`Assets/ProyectoFinal/UI/MainMenuPanelSettings.asset`):**
  - Configurado en `Scale With Screen Size` (`1920x1080`, `Match = 0.5`).

### 3. Sistema de Audio y Controlador del Menú (`Assets/ProyectoFinal/Scripts/UI/`)
- **`AudioSettingsManager.cs`:**
  - Gestiona el volumen de **Música** y **Sonido (SFX)** guardando/cargando preferencias en `PlayerPrefs` (`"MusicVolume"` y `"SfxVolume"`).
  - Crea o vincula un `AudioSource` para música ambiental (si hay clips de ambiente/mar en el proyecto los asigna en loop; si no, deja el `AudioSource` listo y regula `AudioListener.volume` / grupos de audio de efectos de la escena como el motor/agua del barco sin generar errores por clips nulos).
- **`MainMenuController.cs`:**
  - Suscribe los eventos `clicked` de los botones y `RegisterValueChangedCallback` de los sliders en `OnEnable()` y los desuscribe en `OnDisable()`.
  - **Al pulsar `Jugar`:**
    1. Oculta la interfaz del menú principal (`root.style.display = DisplayStyle.None`).
    2. Realiza una transición suave de posición y rotación desde `MainMenuCamera` hasta la cámara de `PlayerCapsuleExplorer` (o activa `Main Camera` tras la interpolación de ~`1.2s`), habilita `CapsuleWalkerController` y bloquea el cursor para explorar.
  - **Al pulsar `Opciones` / `Volver`:** alterna visibilidad entre `MainPanel` y `OptionsPanel`.
  - **Al pulsar `Salir`:** ejecuta `Application.Quit()` (y detiene el Play Mode dentro de `#if UNITY_EDITOR`).
  - **Tecla `Escape` (mediante `InputAction`):** si el jugador está explorando y pulsa `Escape`, permite volver a mostrar el menú principal con el cursor libre.

### 4. Montaje en Escena y Validación
- Crea un GameObject `UI_MainMenu` en `ProyectoFinal_ShaderGraph.unity` con `UIDocument` (asignando `MainMenu.uxml` y `MainMenuPanelSettings.asset`), `MainMenuController` y `AudioSettingsManager`.
- Verifica que al dar **Play** aparezca el menú sobre el entorno 3D vivo, los sliders de Música y Sonido actualicen sus valores correctamente, **Jugar** ceda el control a la cápsula exploradora y **Salir** cierre la ejecución con `0 errors` en consola.