# Tarea 02: `JetBoat` Navegando en el Agua + 1 Visual Effect Graph (`VFX_BoatWake`)

## Contexto
Usa el paquete Visual Effect Graph ya instalado en el proyecto y el prefab `Assets/Objects/boats/JetBoat.prefab` dentro de la escena `ProyectoFinal_ShaderGraph.unity`.

## Instrucciones para Unity MCP

1. **Instanciar y preparar `JetBoat` en la bahía:**
   - Instancia `Assets/Objects/boats/JetBoat.prefab` dentro de `Island Level -> Environment Objects` (en zona de agua abierta frente al muelle, por ejemplo alrededor de `Y = 0` sin colisionar con el muelle ni las rocas).
   - Configura su `Rigidbody` como `isKinematic = true` (o desactiva scripts de física previos que requieran collider en el agua) para que el barco no se hunda a través del plano visual del agua.

2. **Script modular de navegación (`Assets/ProyectoFinal/Scripts/BoatNavigator.cs`):**
   - Crea un componente limpio en C# (`BoatNavigator`) con parámetros serializados: velocidad de avance (`moveSpeed`), radio/puntos de ruta cerrados en el agua (`waypoints` o trayectoria elíptica suavizada con `Vector3.SmoothDamp` / `Quaternion.Slerp`), y flotabilidad visual sincronizada con las olas pequeñas (`waveAmplitude = 0.09f`, `waveFrequency`, cabeceo `pitch` y balanceo `roll` sutiles alrededor de `Y = 0`).
   - Asigna `BoatNavigator` al `JetBoat` de la escena para que navegue automáticamente al entrar en Play.

3. **Crear 1 Visual Effect Graph (`Assets/ProyectoFinal/VFX/VFX_BoatWake.vfx`):**
   - Crea el asset `VFX_BoatWake.vfx` con dos sistemas en el mismo grafo:
     1. **Estela de espuma en superficie:** Spawn constante (`Rate ~ 45/s`) en la popa a ras de agua (`Y ≈ 0.03`), partículas horizontales (`Orient: Along Velocity` o plano XZ) que se expanden en tamaño (`Size over Life`), usan textura suave/ruido con color blanco-turquesa claro y desvanecen su `Alpha` en `1.8s`–`2.5s`.
     2. **Salpicaduras de agua:** Spawn de gotas pequeñas (`Rate ~ 25/s`) con velocidad inicial hacia atrás y ligeramente hacia arriba (`+Y`), gravedad (`-9.81`), vida corta (`0.5s`–`0.8s`) y fade-out suave.
   - Añade un `Visual Effect` component hijo del `JetBoat` posicionado en la popa (`Engine` / parte trasera a nivel del agua) asignando `VFX_BoatWake.vfx`.

4. **Validación:**
   - Compila scripts, guarda el `.vfx`, el prefab/escena y verifica `0 errors` en consola.