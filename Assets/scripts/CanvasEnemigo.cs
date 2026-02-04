using UnityEngine;

public class CanvasEnemigo : MonoBehaviour
{
   
    void Update()
    {
        transform.LookAt(Camera.main.transform.position);
    }
}
