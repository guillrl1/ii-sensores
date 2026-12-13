using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Ejercicio 2: personaje controlado con la brújula, el acelerómetro, el GPS y la pantalla táctil.
public class Personaje : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 6f;
    public float velocidadGiro = 4f;
    public float zonaMuerta = 0.1f;

    [Header("Salto: golpe hacia arriba, en g (en reposo vale 1)")]
    public float umbralSalto = 2f;

    [Header("Rango GPS válido")]
    public float latitudMin;
    public float latitudMax;
    public float longitudMin;
    public float longitudMax;
    public float segundosHastaMorir = 5f;

    public Text texto;

    Animator animador;
    Quaternion calibracion;
    bool calibrado;
    float tiempoFuera;

    void Start()
    {
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        animador = GetComponentInChildren<Animator>();
        if (Accelerometer.current != null) InputSystem.EnableDevice(Accelerometer.current);
    }

    void OnDisable()
    {
        if (Accelerometer.current != null) InputSystem.DisableDevice(Accelerometer.current);
    }

    void Update()
    {
        bool dentro = EnRango();
        tiempoFuera = dentro ? 0f : tiempoFuera + Time.deltaTime;
        bool muerto = tiempoFuera > segundosHastaMorir;
        animador.SetBool("Death", muerto);

        if (!muerto) MirarAlNorte();

        Vector3 inclinacion = LeerInclinacion();
        Vector3 direccion = Vector3.zero;   // fuera del rango se ignora el acelerómetro (Idle)
        if (dentro)
        {
            // La z se invierte: el sensor mide desde el punto de vista del móvil, no del personaje
            direccion = new Vector3(ZonaMuerta(inclinacion.x), 0f, ZonaMuerta(-inclinacion.z));
            Acciones(inclinacion);
        }
        Mover(direccion);

        bool hayGps = Input.location.status == LocationServiceStatus.Running;
        LocationInfo gps = hayGps ? Input.location.lastData : default;
        texto.text = $"Rumbo: {Input.compass.trueHeading:F0}º\n" +
                     $"Inclinación: x {direccion.x:F2}  z {direccion.z:F2}\n" +
                     (hayGps ? $"GPS: {gps.latitude:F5}, {gps.longitude:F5}\n" : "GPS: sin señal\n") +
                     (dentro ? "Dentro del rango" : $"FUERA DEL RANGO ({tiempoFuera:F0} s)");
    }

    // a) trueHeading es el ángulo entre el norte y la parte superior de la pantalla (ya en horizontal),
    // así que girando ese ángulo en sentido contrario el personaje apunta siempre al norte real.
    void MirarAlNorte()
    {
        Quaternion norte = Quaternion.Euler(0f, -Input.compass.trueHeading, 0f);
        transform.rotation = Quaternion.Slerp(transform.rotation, norte, velocidadGiro * Time.deltaTime);
    }

    // b) La postura en la que se sujeta el móvil al empezar se toma como "plano" (gravedad = (0,-1,0)).
    Vector3 LeerInclinacion()
    {
        Vector3 aceleracion = Accelerometer.current != null ? Accelerometer.current.acceleration.ReadValue() : Vector3.zero;
        if (!calibrado && aceleracion != Vector3.zero)
        {
            calibracion = Quaternion.FromToRotation(aceleracion, Vector3.down);
            calibrado = true;
        }
        return calibracion * aceleracion;
    }

    float ZonaMuerta(float valor)
    {
        return Mathf.Abs(valor) < zonaMuerta ? 0f : valor;
    }

    void Mover(Vector3 direccion)
    {
        // Space.Self: "adelante" es hacia donde mira el personaje; de lado se mueve sin girarse
        direccion = Vector3.ClampMagnitude(direccion, 1f);
        transform.Translate(direccion * velocidad * Time.deltaTime, Space.Self);

        // La dirección elige la animación en el Blend Tree
        Vector3 d = direccion.normalized;
        animador.SetFloat("X", d.x, 0.1f, Time.deltaTime);
        animador.SetFloat("Z", d.z, 0.1f, Time.deltaTime);
    }

    // c) Sin señal de GPS no se puede saber si ha salido, así que se considera dentro.
    bool EnRango()
    {
        if (Input.location.status != LocationServiceStatus.Running) return true;
        LocationInfo gps = Input.location.lastData;
        return gps.latitude >= latitudMin && gps.latitude <= latitudMax
            && gps.longitude >= longitudMin && gps.longitude <= longitudMax;
    }

    // d) Attack al tocar la pantalla y Jump con un golpe hacia arriba.
    void Acciones(Vector3 inclinacion)
    {
        // Solo desde el estado de movimiento, para no encadenar disparos
        if (!animador.GetCurrentAnimatorStateInfo(0).IsName("Movimiento") || animador.IsInTransition(0)) return;

        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
            animador.SetTrigger("Attack");
        else if (-inclinacion.y > umbralSalto)
            animador.SetTrigger("Jump");
    }
}
