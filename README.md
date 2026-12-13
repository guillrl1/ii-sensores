# Universidad de La Laguna (ULL)
## Grado en Ingeniería Informática - Interfaces Inteligentes
### Interfaces Multimodales: Uso de componentes en Unity3D (Parte 2) – Sensores del móvil

**Hecho por:**
- Guillermo López Concepción – alu0101620459@ull.edu.es
- Manuel Cadenas García – alu0101636849@ull.edu.es

En esta práctica usamos los sensores del móvil desde Unity: los del **Input System** (acelerómetro, giroscopio, luz, etc.), la **brújula** y el **GPS**. Está hecha en Unity 6.5 (6000.5.11f1, URP).

📱 **APK:** [Apk/Practica_Sensores.apk](Apk/Practica_Sensores.apk). Tiene dos escenas, una por ejercicio, y un botón arriba a la derecha para cambiar de una a otra. Al abrirla hay que aceptar los permisos de ubicación (precisa) y de actividad física (contador de pasos).

> Las fotos y GIFs están grabados en el editor de Unity con **valores de sensores simulados**. No son medidas reales.

---

## Ejercicio 1: Valores de todos los sensores

### Cómo lo hemos resuelto
- Los sensores están deshabilitados por defecto, así que recorremos `InputSystem.devices` y los habilitamos con `InputSystem.EnableDevice()`. Al salir de la escena se deshabilitan con `InputSystem.DisableDevice()`.
- Cada línea de la UI muestra un sensor. Si el móvil no lo tiene, su `current` es `null` y aparece "no disponible".
- El contador de pasos se habilita después de aceptar el permiso `ACTIVITY_RECOGNITION`, que hemos añadido en el [AndroidManifest.xml](Scripts/AndroidManifest.xml).

Scripts: [Sensores.cs](Scripts/Sensores.cs), [Localizacion.cs](Scripts/Localizacion.cs)

### Demostración
![Sensores](Gifs/01_sensores.gif)

![Foto de los sensores](Fotos/01_sensores.png)

### Valores esperados en La Laguna
Son **estimaciones, no medidas**: lo que debería salir con el móvil quieto, boca arriba y apuntando al norte, a unos 550 m de altitud. Sirven para comprobar si las medidas reales tienen sentido.

| Sensor | Laboratorio | Jardín de la ESIT |
|---|---|---|
| Accelerometer (g) | (0, 0, -1) | (0, 0, -1) |
| Gyroscope (rad/s) | (0, 0, 0) | (0, 0, 0) |
| GravitySensor (g) | (0, 0, -1) | (0, 0, -1) |
| AttitudeSensor | (0, 0, 0, 1) | (0, 0, 0, 1) |
| LinearAccelerationSensor (g) | (0, 0, 0) | (0, 0, 0) |
| MagneticFieldSensor (μT) | módulo ≈ 39, alterado por ordenadores y metal | módulo ≈ 39 |
| LightSensor (lux) | 300 - 500 | 10 000 - 50 000 de día |
| PressureSensor (hPa) | ≈ 950 | ≈ 950 |
| ProximitySensor (cm) | 5 (nada delante) | 5 (nada delante) |
| HumiditySensor (%) | no disponible en casi ningún móvil | no disponible en casi ningún móvil |
| AmbientTemperatureSensor (ºC) | no disponible en casi ningún móvil | no disponible en casi ningún móvil |
| StepCounter (pasos) | pasos desde que se encendió el móvil | el del laboratorio más los pasos hasta el jardín |
| Brújula (º) | ≈ 0, menos precisa en interior | ≈ 0 |
| GPS (lat, lon, alt) | 28,483, -16,322, ≈ 550 m, menos preciso en interior | 28,483, -16,322, ≈ 550 m |

### Medidas reales
Móvil utilizado: _pendiente_

| Sensor | Laboratorio | Jardín de la ESIT |
|---|---|---|
| Accelerometer (g) | | |
| Gyroscope (rad/s) | | |
| GravitySensor (g) | | |
| AttitudeSensor | | |
| LinearAccelerationSensor (g) | | |
| MagneticFieldSensor (μT) | | |
| LightSensor (lux) | | |
| PressureSensor (hPa) | | |
| ProximitySensor (cm) | | |
| HumiditySensor (%) | | |
| AmbientTemperatureSensor (ºC) | | |
| StepCounter (pasos) | | |
| Brújula (º) | | |
| GPS (lat, lon, alt) | | |

---

## Ejercicio 2: Personaje controlado con el móvil

Toda la lógica está en [Personaje.cs](Scripts/Personaje.cs) y los valores (velocidad, zona muerta, umbral de salto, rango GPS, segundos hasta morir) se cambian en el Inspector. La cámara sigue al personaje sin girar con él ([CamaraSeguir.cs](Scripts/CamaraSeguir.cs)).

### a) Mira siempre al norte
La pantalla se fija en `ScreenOrientation.LandscapeLeft`. `Input.compass.trueHeading` da el ángulo entre el norte y la parte superior de la pantalla, así que el personaje gira ese mismo ángulo en sentido contrario. El giro se suaviza con `Quaternion.Slerp` y mientras tanto sigue en Idle.

![Mira al norte](Gifs/02_norte.gif)

Con el móvil apuntando al este (rumbo 90º), el norte queda a la izquierda:

![Rumbo 90](Fotos/02_norte_rumbo_90.png)

### b) Se mueve al inclinar el móvil
- La velocidad es proporcional a la inclinación que mide el acelerómetro, con la `z` invertida.
- Si el valor de un eje es menor que 0,1 (zona muerta) se toma como 0.
- La postura del móvil al entrar en la escena se toma como posición "plana", para poder sujetarlo con comodidad.
- Se desplaza con `Space.Self`, por lo que se mueve de lado sin dejar de mirar al norte.

| Inclinación | Animación |
|---|---|
| Plano, dentro de la zona muerta | Idle |
| Adelante / atrás | RunForward / RunBackward |
| Izquierda / derecha | RunLeft / RunRight |
| Adelante + izquierda / derecha | RunForwardLeft / RunForwardRight |

Las animaciones están en un Blend Tree 2D con Idle en el centro y una carrera por cada dirección.

Adelante, atrás, izquierda, derecha y las dos diagonales:

![Movimiento](Gifs/03_movimiento.gif)

La velocidad aumenta con la inclinación. Los primeros 3º no mueven al personaje por la zona muerta:

![Velocidad proporcional](Gifs/04_velocidad.gif)

| Adelante | Adelante + derecha |
|---|---|
| ![Adelante](Fotos/03_adelante.png) | ![Adelante y derecha](Fotos/04_adelante_derecha.png) |

### c) Se detiene fuera del rango GPS
El rango válido es la zona de la ESIT: latitud de 28,480 a 28,485 y longitud de -16,325 a -16,318. Si `Input.location.lastData` se sale, se ignora el acelerómetro y el personaje pasa a Idle. A los 5 segundos fuera se reproduce Death y, al volver al rango, vuelve a Idle. Si no hay señal de GPS se considera que está dentro.

![Rango GPS](Gifs/05_rango_gps.gif)

![Fuera del rango](Fotos/05_fuera_del_rango.png)

### d) Attack y Jump
Los dos son parámetros Trigger del Animator y, al terminar, vuelven solos al estado de movimiento.

- **Attack:** al tocar la pantalla (`Touchscreen.current.primaryTouch`).
- **Jump:** con un golpe del móvil hacia arriba, cuando la aceleración vertical supera los 2 g (en reposo vale 1).

| Attack | Jump |
|---|---|
| ![Attack](Gifs/06_attack.gif) | ![Jump](Gifs/07_jump.gif) |
| ![Foto Attack](Fotos/06_attack.png) | ![Foto Jump](Fotos/07_jump.png) |

### Personaje utilizado
Usamos el *Mini Legion Footman* de las prácticas anteriores. No trae carreras por dirección ni salto, así que todas las direcciones usan su animación Run y Jump usa Victory.

---

## Contenido del repositorio
- `Scripts/`: código de la práctica. [ConstructorPractica.cs](Scripts/ConstructorPractica.cs) va en `Assets/Editor` y genera el Animator y las dos escenas desde el menú **Práctica**.
- `Gifs/` y `Fotos/`: demostraciones.
- `Apk/`: aplicación para Android.

No se incluyen los modelos de la Asset Store porque su licencia no permite redistribuirlos.
