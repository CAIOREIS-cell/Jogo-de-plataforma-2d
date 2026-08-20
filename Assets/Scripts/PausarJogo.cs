using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PausarJogo : MonoBehaviour
{

    // Pausar e despausar jogo
    public bool jogoPausado;

    void Start()
    {
        Time.timeScale = 1f;
        jogoPausado = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            Pausar();
            // Debug.Log serve para mostrar uma msg no console da Unity
            Debug.Log("Tecla P pressionada!");
        }
    }

    private void Pausar()
    {
        if (jogoPausado == false)
        {
            // o comando Time.timeScale ajusta a velocidade q o jogo esta rolando
            Time.timeScale = 0f;
            jogoPausado = true;
        }
        else
        {
            Time.timeScale = 1f;
            jogoPausado = false;
        }
    }
}
