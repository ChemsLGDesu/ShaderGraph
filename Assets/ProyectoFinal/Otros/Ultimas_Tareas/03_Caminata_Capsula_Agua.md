# Tarea 04: Reemplazar Vuelo por Cápsula Caminante con Colisión en Terreno, Muelles y Agua

## Contexto
`ExploradorCamaraController` ya existe en `Assets/ProyectoFinal/Scripts/`, pero vuela libremente y atraviesa mallas. Actualiza `ProyectoFinal_ShaderGraph.unity` para que el jugador sea una **cápsula con física/gravedad que camine por la arena y los muelles y colisione sobre el agua**, usando exclusivamente `UnityEngine.InputSystem` (prohibido usar `UnityEngine.Input`).

## Instrucciones para Unity MCP

1. **Asegurar colisiones en muelles y agua (`ProyectoFinal_ShaderGraph.unity`):**
   - Revisa las pasarelas y tablas del muelle dentro de `Island Level -> Environment Objects` y añade `BoxCollider` o `MeshCollider` a las piezas que no tengan collider para caminar sobre ellas sin atravesarlas.
   - En `Island Level -> Water`, añade un `BoxCollider` ajustado a la superficie del agua (`Y = 0`) para que la cápsula colisione físicamente con la superficie y no se hunda.

2. **Crear el jugador Cápsula (`PlayerCapsuleExplorer`) en la escena:**
   - Si existe `PlayerSphereExplorer` de una prueba previa, elimínalo.
   - Crea un GameObject raíz vacío llamado `PlayerCapsuleExplorer` en la playa (zona de arena despejada cerca del muelle, apoyado sobre el terreno) con un `CharacterController` (`Radius = 0.5`, `Height = 2.0`, `Center = (0, 1.0, 0)`, `Step Offset = 0.45`, `Slope Limit = 50`).
   - Crea un hijo primitivo `Capsule` (`CapsuleVisual`) en `Local Position = (0, 1.0, 0)`, `Scale = (1, 1, 1)`, elimina su `CapsuleCollider` para no interferir con el `CharacterController` y asígnale un material limpio.
   - Emparenta la `Main Camera` dentro de `PlayerCapsuleExplorer` y desactiva el script de vuelo anterior en `Main Camera`.

3. **Crear script de caminata (`Assets/ProyectoFinal/Scripts/CapsuleWalkerController.cs`):**
   - Implementa un `InputActionMap` autocontenido con `UnityEngine.InputSystem` (habilitado/deshabilitado en `OnEnable()`/`OnDisable()` mediante eventos `performed`/`canceled`, evitando cadenas `if/else` y manteniendo `Update()` limpio):
     - `WASD`: caminar sobre arena, muelles y superficie del agua, rotando suavemente `CapsuleVisual` hacia la dirección de movimiento.
     - `Space`: saltar (gravedad `-18f`, verificando `isGrounded` o contacto con agua).
     - `Left Shift`: correr.
     - `Ratón` (clic derecho mantenido o cursor bloqueado) + `Escape` para liberar cursor: rotación orbital de cámara.
     - `V`: alternar entre **vista en 3.ª persona** (activada por defecto, orbitando alrededor de `Y = 1.4` para ver la cápsula completa pisando arena, muelles y agua) y **vista en 1.ª persona** (a altura de ojos `Y = 1.65`).
   - **Colisión e interacción con el agua (`Water`):**
     - Al contactar la superficie de `Water` (`Y <= 0.05f`), la cápsula se mantiene sobre el agua sin hundirse, aplica un ligero vaivén de flotación (`Mathf.Sin(Time.time * 2.5f) * 0.04f`) y reduce suavemente la velocidad por resistencia del agua (`waterDrag = 0.75f`).

4. **Validación:**
   - Asigna `CapsuleWalkerController` a `PlayerCapsuleExplorer`, guarda la escena `ProyectoFinal_ShaderGraph.unity` y confirma `0 errors` en consola.