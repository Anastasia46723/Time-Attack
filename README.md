# Time Attack

Plataformas 2D en Unity 6 con tiempo límite.

## Objetivo
Coger la llave en lo alto del nivel y llegar a la puerta (checkpoint final) antes de que se acabe el tiempo.
Cada checkpoint (bandera amarilla) suma segundos al contador. La puerta solo se abre con la llave.

## Controles
- **A / D** o **flechas** — moverse
- **Espacio** — saltar
- (también funciona con mando: stick izquierdo y botón A)

## Reglas
- El tiempo empieza en 15 segundos y baja sin parar.
- Cada checkpoint da tiempo extra **una sola vez** y se vuelve verde al cogerlo.
- Si el tiempo llega a 0, aparece «¡Se acabó el tiempo!» y el nivel se reinicia.
- Si tocas un enemigo o caes al vacío, el nivel se reinicia.
- Si llegas a la puerta sin la llave, aparece «Necesitas la llave».
- Con la llave, la puerta da la victoria: «¡Has ganado!».

## Scripts
- **PlayerScript** — movimiento, salto con detección de suelo (`OverlapCircle`), giro del sprite y muerte al caer.
- **TimerScript** — cuenta atrás, texto en pantalla, victoria y derrota (`AddTime`, `Win`).
- **CheckpointScript** — suma tiempo al pasar por un checkpoint.
- **KeyScript** — recoger la llave.
- **DoorScript** — checkpoint final: con la llave se gana; sin ella, aviso en pantalla.
- **Enemies** — patrulla de los enemigos; al tocar al jugador, muere.
- **CameraScript** — la cámara sigue al jugador.

## Ejecutable
El ejecutable para Windows se entrega aparte (TimeAttack_Build.zip): descomprimir y abrir `Time Attack.exe`.
La carpeta `Build` no está en el repositorio.
