using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inimigos : MonoBehaviour
{
    [Header("Caminho Do Inimigo")]
    // na programcao comeca a contar na posicao/numero 0
    public Transform[] pontosDoCaminho;
    public int pontoAtual;
    [Header("Movimento Do Inimigo")]
    
    public float velocidadeDoInimigo;
    public float ultimaPosicaoX;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pontoAtual = 0;
        transform.position = pontosDoCaminho[0].position;
    }

    // Update is called once per frame
    void Update()
    {
        MoverInimigo();
        EspelharInimigo();
    }

    private void MoverInimigo()
    {
        // Move o inimigo para o proximo ponto
        transform.position = Vector2.MoveTowards(transform.position, pontosDoCaminho[pontoAtual].position, velocidadeDoInimigo * Time.deltaTime);

        // Verifica se o inimigo chegou no ponto que tinha q chegar
        if(transform.position == pontosDoCaminho[pontoAtual].position)
        {
            // Troca o proximo ponto que o inimigo tem de ir 
            pontoAtual += 1;
            // Armazena a posicao X do inimigo
            ultimaPosicaoX = transform.localPosition.x;

            // Verifica se o proximo ponto existe no array
            if(pontoAtual >= pontosDoCaminho.Length)
            {
                pontoAtual = 0;
            }
        }
    }

    private void EspelharInimigo()
    {
        // Espelha o sprite do inimigo dependendo da sua direcao (usando a variavel ultimaPosicaoX)
        if(transform.localPosition.x < ultimaPosicaoX)
        {
            GetComponent<SpriteRenderer>().flipX = false;
        }
        else if(transform.localPosition.x > ultimaPosicaoX)
        {
            GetComponent<SpriteRenderer>().flipX = true;
        }
    }
}
