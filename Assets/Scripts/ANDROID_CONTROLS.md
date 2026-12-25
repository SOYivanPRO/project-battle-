# Controles táctiles de Project Battle 0.1

La interfaz táctil se crea automáticamente en dispositivos Android.

## Controles incluidos
- Joystick inferior izquierdo: movimiento del personaje.
- Arrastrar el lado derecho de la pantalla: girar la cámara.
- Botón ATACAR: lanzar el proyectil de energía.
- Botón SALTAR: hacer que el personaje salte.

## Configuración en Unity
1. Copia todos los scripts de esta carpeta al proyecto Unity.
2. Selecciona el objeto del jugador.
3. Asegúrate de que tenga un CharacterController.
4. Añade PlayerController y asigna la cámara en Camera Transform.
5. PlayerController requiere MobileControlsUI; Unity lo añade automáticamente.
6. Usa un EventSystem si tu escena ya tiene uno; si no, la interfaz crea uno al iniciar en Android.
7. Compila y prueba en un dispositivo Android en orientación horizontal.

La interfaz solo aparece cuando se ejecuta en una plataforma móvil. En el Editor y PC se conservan los controles de teclado y mouse.
