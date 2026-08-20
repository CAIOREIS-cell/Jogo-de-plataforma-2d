using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VidaDoJogador : MonoBehaviour
{
    [Header("Referencias")]
    public GameObject efeitoDeExplosao;
    private Rigidbody2D oRigidbody2D;
    private Animator oAnimator;
    
    [Header("Valores")]
    public float tempoParaDestruirOJogador;

    void Awake()
    {
        oRigidbody2D = GetComponent<Rigidbody2D>();
        oAnimator = GetComponent<Animator>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void MachucarJogador()
    {
        SFXManager.instance.somDeDano.Play();
        // Object.FindAnyObjectByType msm coisa que FindObjectOfType, versao atualizada da unity n aceita FindObjectOfType
        Object.FindAnyObjectByType<MovimetoDoJogador>().jogadorEstaVivo = false;
        //oRigidbody2D.linearVelocity = new Vector2(0f, 0f);
        oRigidbody2D.linearVelocity = Vector2.zero;
        oAnimator.Play("jogador-levando-dano");

        StartCoroutine(DestruirJogador());
    }

       //Coroutine as linhas só vão rodar quando o tempo estimado passar
    private IEnumerator DestruirJogador()
    {
        yield return new WaitForSeconds(tempoParaDestruirOJogador);
        // Object.FindAnyObjectByType<> serve para acessar voids PUBLICOS de outrtos scripts
        Object.FindAnyObjectByType<GameManager>().GameOver();
        Instantiate(efeitoDeExplosao, transform.position, transform.rotation);
        Destroy(this.gameObject);
    }

}
