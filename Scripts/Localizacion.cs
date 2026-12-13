using System.Collections;
using UnityEngine;
using UnityEngine.Android;

// Pide los permisos y enciende el GPS y la brújula. Se usa en las dos escenas.
public class Localizacion : MonoBehaviour
{
    public const string PermisoPasos = "android.permission.ACTIVITY_RECOGNITION";

    IEnumerator Start()
    {
        Permission.RequestUserPermissions(new[] { Permission.FineLocation, PermisoPasos });
        yield return new WaitUntil(() => Permission.HasUserAuthorizedPermission(Permission.FineLocation));

        Input.location.Start(1f, 1f);   // precisión y distancia de actualización en metros
        Input.compass.enabled = true;
    }
}
