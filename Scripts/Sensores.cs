using UnityEngine;
using UnityEngine.Android;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Gyroscope = UnityEngine.InputSystem.Gyroscope;

// Ejercicio 1: muestra en la UI los valores de todos los sensores del móvil.
public class Sensores : MonoBehaviour
{
    public Text texto;

    void Start()
    {
        // Los sensores están deshabilitados por defecto
        foreach (InputDevice d in InputSystem.devices)
            if (d is Sensor && d is not StepCounter) InputSystem.EnableDevice(d);
    }

    void OnDisable()
    {
        foreach (InputDevice d in InputSystem.devices)
            if (d is Sensor && d.enabled) InputSystem.DisableDevice(d);
    }

    void Update()
    {
        // El contador de pasos necesita que el usuario haya aceptado antes el permiso
        if (StepCounter.current != null && !StepCounter.current.enabled
            && Permission.HasUserAuthorizedPermission(Localizacion.PermisoPasos))
            InputSystem.EnableDevice(StepCounter.current);

        bool hayGps = Input.location.status == LocationServiceStatus.Running;
        LocationInfo gps = hayGps ? Input.location.lastData : default;

        texto.text =
            Linea("Accelerometer", Accelerometer.current?.acceleration, "g") +
            Linea("Gyroscope", Gyroscope.current?.angularVelocity, "rad/s") +
            Linea("GravitySensor", GravitySensor.current?.gravity, "g") +
            Linea("AttitudeSensor", AttitudeSensor.current?.attitude, "") +
            Linea("LinearAccelerationSensor", LinearAccelerationSensor.current?.acceleration, "g") +
            Linea("MagneticFieldSensor", MagneticFieldSensor.current?.magneticField, "μT") +
            Linea("LightSensor", LightSensor.current?.lightLevel, "lux") +
            Linea("PressureSensor", PressureSensor.current?.atmosphericPressure, "hPa") +
            Linea("ProximitySensor", ProximitySensor.current?.distance, "cm") +
            Linea("HumiditySensor", HumiditySensor.current?.relativeHumidity, "%") +
            Linea("AmbientTemperatureSensor", AmbientTemperatureSensor.current?.ambientTemperature, "ºC") +
            Linea("StepCounter", StepCounter.current?.stepCounter, "pasos") +
            $"Brújula: {Input.compass.trueHeading:F0}º respecto al norte\n" +
            (hayGps ? $"GPS: lat {gps.latitude:F5}, lon {gps.longitude:F5}, alt {gps.altitude:F0} m"
                    : $"GPS: sin señal ({Input.location.status})");
    }

    string Linea(string nombre, InputControl control, string unidad)
    {
        return control == null ? $"{nombre}: no disponible\n"
                               : $"{nombre}: {control.ReadValueAsObject():F2} {unidad}\n";
    }
}
