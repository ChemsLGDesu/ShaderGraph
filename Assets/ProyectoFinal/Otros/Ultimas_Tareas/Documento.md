# Tarea 05: Escanear `Assets/ProyectoFinal` y Generar Documento Word (`.docx`) Editable

## Alcance y Reglas Estrictas
- **Alcance exclusivo:** Escanea **únicamente** el directorio `Assets/ProyectoFinal` y sus subcarpetas (`Materials`, `Otros`, `Scripts`, `ShaderGraphs`, `SubShaders`, `Terreno`, `Texturas`, `UI`, `VFX`).
- **Prohibido** escanear otras carpetas de `Assets/` (como `Objects`, `AddressableAssetsData`, paquetes externos, etc.) y **ignora** todos los archivos `.meta`.
- **NO** modifiques ni borres ningún archivo dentro de `Assets/ProyectoFinal` ni la escena de Unity.
- El archivo de salida debe guardarse en la raíz del repositorio como **`Documentacion_ProyectoFinal.docx`** (fuera de `Assets/` para no generar archivos `.meta` innecesarios). Si creas un script auxiliar en Python (`python-docx`) para construir el `.docx`, elimínalo al terminar.

## Instrucciones de Escaneo e Inspección Técnica

Inspecciona cada subcarpeta de `Assets/ProyectoFinal` y extrae los datos reales de los archivos que encuentres:

1. **`ShaderGraphs` y `SubShaders` (`.shadergraph`, `.shadersubgraph`):**
   - Lista cada shader y subshader encontrado, su tipo (URP Lit, URP Unlit, Transparent, etc.), sus propiedades expuestas y una explicación técnica breve de cómo funciona su grafo (por ejemplo: desplazamiento de vértices, `Gradient Noise`, `Scene Depth`, `Fresnel`, cálculo de espuma, normales animadas, etc.).
2. **`Materials` (`.mat`):**
   - Lista cada material, qué shader tiene asignado y una tabla con sus propiedades configuradas y valores numéricos (formateados con punto decimal a 2 decimales, ej. `1.80`).
3. **`Scripts` (`.cs`, incluyendo subcarpetas como `UI`):**
   - Lista cada script, su propósito funcional, componentes clave que utiliza (`InputSystem`, `UIDocument`, `CharacterController`, etc.) y resumen de sus métodos principales.
4. **`UI` (`.uxml`, `.uss`, `PanelSettings`):**
   - Describe la estructura del menú principal en UI Toolkit, pantallas/paneles (`MainPanel`, `OptionsPanel`), controles interactivos (`Jugar`, `Opciones`, `Salir`, sliders de Música y Sonido) y estilos aplicados.
5. **`VFX` (`.vfx`):**
   - Documenta el Visual Effect Graph creado, los sistemas/contextos que contiene (Spawn, Initialize, Update, Output) y su función en la escena.
6. **`Terreno`, `Texturas` y `Otros`:**
   - Inventaría los assets, texturas, prefabs, mallas o archivos de apoyo presentes en estas carpetas indicando su formato y uso dentro del proyecto.

## Estructura del Documento Word (`Documentacion_ProyectoFinal.docx`)

Genera un `.docx` limpio, bien estilizado (títulos jerárquicos, tablas con encabezados sombreados, fuentes legibles y espacios preparados para que el usuario edite o pegue capturas después) con las siguientes secciones:

1. **Carátula / Datos Generales** (con campos editables: Título del Proyecto, Curso, Integrantes, Fecha, Motor: Unity 6 URP).
2. **Resumen Ejecutivo y Arquitectura de `Assets/ProyectoFinal`** (árbol de carpetas real encontrado y objetivo del proyecto).
3. **Desarrollo de Shader Graphs y SubShaders** (explicación detallada de cada grafo y subgrafo + espacio reservado `[Insertar captura del grafo aquí]`).
4. **Configuración de Materiales** (tablas con parámetros y valores reales extraídos de `.mat`).
5. **Visual Effect Graph (`VFX`)** (explicación del efecto de partículas y su integración + espacio reservado `[Insertar captura del VFX aquí]`).
6. **Interfaz de Usuario con UI Toolkit (`UI`)** (estructura `.uxml`/`.uss` del menú principal y opciones de audio + espacio reservado `[Insertar captura del menú aquí]`).
7. **Programación y Controladores en C# (`Scripts`)** (descripción modular de cada script y flujo de interacción).
8. **Recursos Complementarios (`Terreno`, `Texturas`, `Otros`)** (tabla inventario de assets).
9. **Pruebas y Conclusiones** (sección con texto base editable para que el usuario lo personalice).

## Validación Final
- Verifica que `Documentacion_ProyectoFinal.docx` se haya creado correctamente en la raíz del proyecto, que no quede ningún script temporal suelto y que la consola de Unity siga con `0 errors`.