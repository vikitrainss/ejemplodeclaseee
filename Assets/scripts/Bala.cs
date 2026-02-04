using UnityEngine;

public class Bala : MonoBehaviour
{
    // VARIABLE GLOBAL
    [Header("MOVIMIENTO BALA")]
    [SerializeField]
    private int velocidad = 50; 
    // EVENTO DE INICIO
    private void Awake()
    {
        Destroy(gameObject, 3.0f);
    }
    // BUCLE DE JUEGO
    private void Update()
    {
        Disparar();
    }
    // MÉTODO DE DISPARO
    private void Disparar()
    {
        transform.Translate(Vector3.forward * velocidad * Time.deltaTime);
    }
    
}

