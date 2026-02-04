using UnityEngine;
using UnityEngine.SceneManagement;
public class PantallaInicio : MonoBehaviour
{
    [SerializeField]
    private GameObject panelGameStart;
    public void CargarEscena()
    {
        SceneManager.LoadScene("Nivel01");
    }
    
}
