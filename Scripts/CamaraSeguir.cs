using UnityEngine;

// La cámara sigue al personaje sin girar con él.
public class CamaraSeguir : MonoBehaviour
{
    public Transform objetivo;
    Vector3 distancia;

    void Start() => distancia = transform.position - objetivo.position;

    void LateUpdate() => transform.position = objetivo.position + distancia;
}
