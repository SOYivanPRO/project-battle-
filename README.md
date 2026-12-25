# PROJECT BATTLE 0.1

Prototipo original de supervivencia 3D en tercera persona para Android, hecho con Unity.

## Qué incluye esta base

- Arena de entrenamiento generada automáticamente al iniciar.
- Personaje controlable en tercera persona.
- Controles táctiles: joystick, cámara, atacar y saltar.
- Cinco enemigos de práctica que persiguen al jugador.
- HUD en pantalla con vida y combatientes restantes.
- Salud, proyectiles de energía y zona que se reduce.
- Configuración inicial Android ARM64 y orientación horizontal.
- Flujo de GitHub Actions para intentar compilar un APK.

## Crear el APK desde Android

No necesitas instalar Unity en tu teléfono. GitHub Actions ejecuta la compilación en la nube:

1. Abre **Settings → Secrets and variables → Actions** en este repositorio.
2. Añade los secretos `UNITY_LICENSE`, `UNITY_EMAIL` y `UNITY_PASSWORD` con los datos/licencia válidos de Unity.
3. Abre la pestaña **Actions** y selecciona **Build Android APK**.
4. Pulsa **Run workflow**. Si termina correctamente, abre esa ejecución y descarga el artefacto **Project-Battle-0.1-APK**.

No compartas esos secretos ni los escribas en archivos del repositorio.

## Configuración

- Unity 2022.3.62f1
- Android ARM64
- Orientación horizontal
- Objetivo de 30 FPS y calidad gráfica baja para móviles modestos
- IL2CPP
- Identificador Android: `com.projectbattle.game`

## Estado

Es una primera base jugable con figuras geométricas de Unity, no un juego terminado. Aún faltan modelos y animaciones originales, sonido, menú e interfaz de salud, optimización y pruebas en teléfonos reales. No incluye multijugador en línea ni recursos oficiales de Free Fire o Naruto.

El APK solo estará disponible si GitHub Actions finaliza sin errores y Unity acepta la licencia configurada.
