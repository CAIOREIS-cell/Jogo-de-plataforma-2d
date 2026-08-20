using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestruirComOTempo : MonoBehaviour
{
    // public alguma coisa termina com ';' ou da erro no codigo
    public float tempoDeVida;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       Destroy(this.gameObject, tempoDeVida);
    }
}
