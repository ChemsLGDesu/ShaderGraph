# Tarea 01: Ajuste Mínimo en `SG_Water` (Solo Tiling + Olas/Espuma en Bordes)

## Reglas Estrictas (NO ROMPER EL SHADER ACTUAL)
- **NO** reemplaces el `Mesh` del objeto `Water` (mantén el `Plane` original de Unity y su escala `(200, 1, 200)`).
- **NO** recrees `SG_Water.shadergraph` desde cero ni cambies `Shallow Color`, `Deep Color`, `Fresnel` ni `Alpha` base.
- Edita **únicamente** los nodos indicados abajo dentro de `Assets/ProyectoFinal/Shaders/SG_Water.shadergraph` y `Assets/ProyectoFinal/Materials/Water.mat`.

## Instrucciones para Unity MCP

1. **Subir el tiling en `Water.mat` y corregir `Normal Strength` en `SG_Water.shadergraph`:**
   - En `SG_Water.shadergraph`, busca la suma de los dos normal maps (`Normal Map A + Normal Map B`). Si pasa por `Multiply` + `Normalize`, reemplaza esos dos nodos por el nodo **`Normal Strength`** (`Add` -> `In`, propiedad `Normal Strength` -> `Strength`) conectado directo a `NormalTS`.
   - En `Water.mat`, cambia `Normal Tiling` de `(100, 100)` a **`(260, 260)`** y `Normal Strength` a **`1.6`** (sin tocar los colores ni opacidades).

2. **Añadir olas/espuma animada con `Gradient Noise` SOLO en los bordes (`WaterDepth`):**
   - Localiza la rama existente de `FoamMask` (donde se usa `Foam Depth` y `WaterDepth`).
   - Crea un nodo **`Gradient Noise`** con UVs en `Position (World)` (`XZ`) desplazadas por `Time * (0.12, 0.08)` y escala `85`.
   - Multiplica la `FoamMask` existente por ese `Gradient Noise` (pasado por `Smoothstep(0.2, 0.85, Noise)`) para que el borde del agua tenga ondas de espuma orgánicas en movimiento sin alterar el resto del océano.

3. **Guardar y verificar:**
   - Guarda `SG_Water.shadergraph`, `Water.mat` y la escena, confirmando `0 errors` en consola.