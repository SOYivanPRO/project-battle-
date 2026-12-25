# Controles táctiles pendientes

Los métodos públicos ya están disponibles en `PlayerController`:
- Joystick virtual: llamar a `SetMoveInput(Vector2)`.
- Arrastre en lado derecho: llamar a `SetLookInput(Vector2)` con el delta del dedo.
- Botón Saltar: llamar a `Jump()`.
- Botón Atacar: llamar a `Attack()`.

La interfaz táctil todavía debe crearse en un Canvas de Unity y conectarse mediante EventTrigger o scripts UI.