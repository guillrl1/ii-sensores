using UnityEngine;
using UnityEngine.SceneManagement;

// Botón para pasar de la escena de sensores a la del personaje y viceversa.
public class CambiarEscena : MonoBehaviour
{
    public void Cambiar() => SceneManager.LoadScene(1 - SceneManager.GetActiveScene().buildIndex);
}
