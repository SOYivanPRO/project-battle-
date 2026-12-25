# PROJECT BATTLE 0.1

Proyecto inicial de juego 3D de supervivencia para Android, desarrollado con Unity.

## Objetivo de plataforma
- Android ARM64 (64 bits)
- Orientación horizontal
- Calidad gráfica inicial: media, ajustable
- Unity 2022.3 LTS o Unity 6

## Estado
Esta es una base de prototipo: movimiento en tercera persona, salud, proyectiles y zona de combate. Todavía no es un APK, no incluye multijugador en línea, modelos finales, mapa terminado ni controles táctiles gráficos.

## Cómo abrir
1. En Unity Hub crea un proyecto **3D Core** llamado `ProjectBattle`.
2. Copia la carpeta `Assets` de este repositorio al proyecto.
3. Abre el proyecto y crea una escena con un suelo, obstáculos, un jugador (Capsule + CharacterController), una cámara y un objeto GameManager.
4. Añade `PlayerController` al jugador y asigna la cámara.
5. Añade `Health` al jugador y a los enemigos.
6. Añade `ShrinkingBattleZone` a un objeto vacío; asigna un cilindro o círculo como visual de zona.

## Compilar Android
En Unity instala Android Build Support, Android SDK & NDK Tools y OpenJDK desde Unity Hub. En Build Profiles selecciona Android y configura:
- Scripting Backend: IL2CPP
- Target Architectures: ARM64
- Orientation: Landscape

La compilación requiere Unity instalado o un servicio de compilación en la nube configurado con una licencia válida de Unity. GitHub solo almacena el código; no compila por sí solo el APK.

## Controles
En el Editor: WASD/flechas, mouse para cámara, clic izquierdo para disparar y Space para saltar.
En Android faltan por conectar los controles UI: joystick para movimiento, zona táctil para cámara y botones para salto/ataque.

## Nota de propiedad intelectual
Nombre y contenido provisional originales. No incluye recursos oficiales de Free Fire ni Naruto. Usa solo modelos, audio, marcas y personajes propios o con licencia.
