using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Variables : MonoBehaviour
{
    public int[] numeros = new int[100];
    void Start()
    {

        for (int i = 0; i < numeros.Length; i++)
        {
            numeros[i] = i;
        }
    }
}
