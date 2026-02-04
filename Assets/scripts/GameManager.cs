using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private GameObject panelGameOver;
    
    public void GameOver()
    {
        panelGameOver.SetActive(true);
        Cursor.lockState = CursorLockMode.Confined;
    }
    public void CargarEscena()
    {
        SceneManager.LoadScene("Nivel01");
    }
}
