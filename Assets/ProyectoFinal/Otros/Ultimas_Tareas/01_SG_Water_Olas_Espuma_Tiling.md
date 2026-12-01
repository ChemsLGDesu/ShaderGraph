# Tarea 01: `SG_Water` — Subir Tiling, Olas Pequeñas con `Gradient Noise` y Espuma Orgánica en Bordes

## Contexto
Trabaja únicamente sobre `SG_Water.shadergraph`, `Water.mat` y el objeto `Water` (`Island Level -> Water`) en `ProyectoFinal_ShaderGraph.unity`. No modifiques `SG_ArenaTerreno` ni el shader de cáusticas porque ya están funcionando correctamente.

## Instrucciones para Unity MCP

1. **Subdividir la malla de `Water` para permitir olas pequeñas:**
   - El objeto `Water` está en `(0, 0, -125)` con escala `(200, 1, 200)`. Si usa el `Plane` por defecto de Unity (10x10 quads), reemplaza su `Mesh` por un plano subdividido de al menos `128x128` quads (guardado en `Assets/ProyectoFinal/Meshes/WaterPlane_128.asset`) conservando el mismo `Transform` y `Water.mat`.

2. **Corregir normales y subir el Tiling en `SG_Water.shadergraph` y `Water.mat`:**
   - En `SG_Water.shadergraph`, reemplaza `Multiply` + `Normalize` después de `Normal Map A + Normal Map B` por el nodo **`Normal Strength`** (`Add` -> `In`, propiedad `Normal Strength` -> `Strength`) conectado directo a `NormalTS`.
   - En `Water.mat`, sube `Normal Tiling` de `(100, 100)` a **`(320, 320)`** y ajusta `Normal Strength` a **`1.8`**.

3. **Olas pequeñas con `Gradient Noise` (`Vertex Position`):**
   - Toma `Position (World)` canales `XZ`, desplázalos con `Time` * `Wave Speed` (`Vector2`, valor base `(0.15, 0.10)`) y conéctalos a un nodo **`Gradient Noise`** con escala `Wave Scale` (`Float`, valor base `18.0`).
   - Remapea la salida de `[0, 1]` a `[-1, 1]`, multiplícala por `Wave Amplitude` (`Float`, valor base `0.09` para olas pequeñas) y súmala al eje **`Y`** de `Position` antes de conectar a **`Vertex -> Position`**.

4. **Espuma orgánica en los bordes del agua (`Gradient Noise` + `WaterDepth`):**
   - Crea dos nodos **`Gradient Noise`** animados en direcciones opuestas con `Time` (escalas `90` y `140` en `World XZ`), combínalos (`Multiply` o promedio) y úsalos para modular `OneMinus(Smoothstep(0, Foam Depth, WaterDepth))` mediante `Smoothstep` (`0.25` a `0.75`), rompiendo la línea recta blanca contra la arena y las rocas.
   - Multiplica el `Alpha` final del agua por `Smoothstep(0, 0.15, WaterDepth)` para difuminar suavemente el borde de contacto con la playa.
   - Conecta `Normal Vector (World)` al `Dot Product` del `Fresnel` en lugar del `Vector 3 (0, 1, 0)` fijo.

5. **Calibración y verificación:**
   - Ajusta en `Water.mat`: `Foam Depth = 0.50`, `Wave Scale = 18.0`, `Wave Amplitude = 0.09`, `Normal Tiling = (320, 320)`, `Normal Strength = 1.8`.
   - Guarda el shader, el material y la escena, confirmando `0 errors` en consola.