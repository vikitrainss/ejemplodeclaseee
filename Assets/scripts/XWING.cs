using UnityEngine;
using UnityEngine.UI;

public class XWING : MonoBehaviour
{

    // VARIABLES GLOBALES
    [Header("MOVIMIENTO")]
    [SerializeField]
    private int velocidad = 20;
    [SerializeField]
    private int velAngular = 125;

    // VARIABLES DEL PREFAB
    [Header("PREFAB")]
    [SerializeField]
    private GameObject prefabBala;

    //VARIABLE DEL ATAQUE
    [Header("ATAQUE")]
    [SerializeField]
    private Transform[] posRot;

    //VARIABLE DE AUDIO FX
    [Header("FX-audio")]
    [SerializeField]
    private AudioSource audioBala;

    //VARIABLE DE SALUD 
    [Header("SALUD")]
    [SerializeField]
    private float saludMax = 100;
    [SerializeField]
    private float saludActual;
    [SerializeField]
    private float potenciaBala = 5;
    [SerializeField]
    private Image barraSalud;
    [SerializeField]
    private ParticleSystem efectomuerte;

    //VARIABLE DE COMUNICACION ENTRE OBJETOS
    [Header("COMUNICACION ENTRE OBJETOS")]
    [SerializeField]
    private GameObject naveEnemiga;
    [SerializeField]
    private Tie metodoGameOver;
    [SerializeField]
    private GameManager gameManager;
    private void Awake()
    {
        audioBala = GetComponent<AudioSource>();
        Cursor.lockState = CursorLockMode.Locked;
        saludActual = saludMax;
        barraSalud.fillAmount = 1;
        metodoGameOver = naveEnemiga.GetComponent<Tie>();  
        efectomuerte.Stop();
    }
    // BUCLE DEL JUEGOS
    private void Update()
    {
        Mover();
        Girar();
        Atacar();
    }

    // METODO DE ATAQUE
    private void Atacar()
    {
        if (Input.GetMouseButtonDown(0))
        {
            audioBala.Play();
            for (int i = 0; i < posRot.Length; i++)
                Instantiate(prefabBala, posRot[i].transform.position, posRot[i].transform.rotation);
        }
    }

    // MÉTODO DE MOVIMIENTO

    private void Mover()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        Vector3 direccion = new Vector3(horizontal, 0, vertical);
        transform.Translate(direccion.normalized * velocidad * Time.deltaTime);
    }
    //METODO DE GIRO
    private void Girar()
    {
        float xMouse = Input.GetAxis("Mouse X");
        float yMouse = Input.GetAxis("Mouse Y");
        Vector3 rotacion = new Vector3(-yMouse, xMouse, 0);
        transform.Rotate(rotacion.normalized * velAngular * Time.deltaTime);
    }

    //EVENTO RECIBIR DAÑO

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("bala"))
        {
            saludActual -= potenciaBala;
            barraSalud.fillAmount = saludActual / saludMax;
            Destroy(other.gameObject);
            if (saludActual <= 0)
                Morir();
        }
    }
    private void Morir()
    {
        Camera.main.transform.SetParent(null);
        efectomuerte.Play();
        Destroy(gameObject, 1.0f);
        metodoGameOver.CancelInvoke("Atacar");  
        gameManager.GameOver();
        
    }
}

    
