using UnityEngine;
using UnityEngine.UI;

public class Tie : MonoBehaviour
{
    [Header("MOVIMIENTO")]
    [SerializeField]
    private int velocidad = 12;
    [SerializeField]
    private int distanciaSeparacion =15;
    private GameObject jugador;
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
    private float saludMax = 50;
    [SerializeField]
    private float saludActual;
    [SerializeField]
    private float potenciaBala = 5;
    [SerializeField]
    private Image barraSalud;
    [SerializeField]
    private ParticleSystem efectomuerte;
    private void Awake()
    {
        jugador = GameObject.FindGameObjectWithTag("Player");
        audioBala = GetComponent<AudioSource>();
        saludActual = saludMax;
        barraSalud.fillAmount = 1;
        efectomuerte.Stop();
    }
    private void Start()
    {
        InvokeRepeating("Atacar", 3.0f, 2.0f);
    }
    private void Update()
    {
        if (jugador == null)
        {
            CancelInvoke("Atacar");
        }
        transform.LookAt(jugador.transform.position);
        SeguirJugador();
    }

    // METODO DE SEGUIMIENTO

    private void SeguirJugador()
    {
       Vector3 vectorDistancia = jugador.transform.position - transform.position;
        float distancia = vectorDistancia.magnitude;
        if (distancia > distanciaSeparacion)
            transform.Translate(Vector3.forward * velocidad * Time.deltaTime);
    }
    public void Atacar()
    {
            audioBala.Play();
            for (int i = 0; i < posRot.Length; i++)
                Instantiate(prefabBala, posRot[i].transform.position, posRot[i].transform.rotation);
    }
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
        efectomuerte.Play();
        Destroy(gameObject, 0.4f);
    }
}