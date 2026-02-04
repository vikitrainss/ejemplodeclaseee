using Unity.VisualScripting;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [Header("Spawn")]
    [SerializeField]
    private Transform[] posRot;
    [Header("Prefab")]
    [SerializeField]
    private GameObject prefabEnemigo;
    private void Start()
    {
        InvokeRepeating("SpawnEnemigos", 0.0f, 10.0f);
    }
    public void SpawnEnemigos()
    {
        for (int i = 0; i < posRot.Length; i++)
            Instantiate(prefabEnemigo, posRot[i].transform.position, posRot[i].transform.rotation);


    }
}
