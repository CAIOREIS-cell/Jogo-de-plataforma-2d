 using System.Collections;
 using System.Collections.Generic; 
 using UnityEngine;

public class MovimetoDoJogador : MonoBehaviour

{
    //[Header](") cabecalho, organizacao
    [Header("Referencias")]
    private Rigidbody2D oRigidbody2D;
    private Animator  oAnimator;

    [Header("Movimento Horizontal")]
    public float velocidadeDoJogador;
    public bool indoParaDireita;

    [Header("Pulo")]
    public bool estaNoChao;
    public float alturaDoPulo;
    public float tamanhoDoRaioDeVerificacao;
    public Transform verificadorDechao;
    public LayerMask layerDoChao;

    [Header("Wall Jump")]
    public bool estaNaParede;
    public bool estaPulandoNaParede; 
    public float forcaXDoWallJump;
    public float forcaYDoWallJump;
    public Transform verificadorDeParede;

    [Header("Vrificacoes")]
    public bool jogadorEstaVivo;

    
    void Awake()
    {
        oRigidbody2D = GetComponent<Rigidbody2D>();
        oAnimator = GetComponent<Animator>();
    }

    // Start is called once before the first execution of Update void Start
    //Caso nao apareca  o projeto verificar em file- OpenRecentScenes- SampleScene 
    void Start()
    {
        jogadorEstaVivo = true;
    }

    // Update is called once per frame
    void Update()
    {
        if(jogadorEstaVivo == true)
        {
            MovimentarJogador();
            Pular();
            WallJump();
        }
    }

    private void MovimentarJogador()
    {
        // cuida do movimento horiizontal do jogador
        float movimentoHorizontal = Input.GetAxis("Horizontal");

        oRigidbody2D.linearVelocity = new Vector2(movimentoHorizontal * velocidadeDoJogador, oRigidbody2D.linearVelocity.y);

        // espelha o jogador dependendo da sua direcao
        if(movimentoHorizontal > 0)
        {
            transform.localScale = new Vector3(1f, 1f, 1f);
            indoParaDireita = true;
        }

        // toca as animacoes do jogador Parado e Andando
        else if(movimentoHorizontal < 0)
        {
            transform.localScale = new Vector3(-1f, 1f, 1f);
            indoParaDireita = false;
        }
        //um '=' é um valor, '==' uma comparacao do valor

        if (movimentoHorizontal == 0 && estaNoChao == true)
        {
            oAnimator.Play("jogador-idle");
        }
        // um '!=' para verificar se um valor nao e igual a outro, coloca '!' na frente

        else if (movimentoHorizontal != 0 && estaNoChao == true && estaNaParede == false)
        {
            oAnimator.Play("jogador-andando");
        }
    }

       // quando se coloca dois && na programacao, esta se criando uma condicao dupla
    private  void Pular()
    {
    
        // Verifica se o jogador esta encostando no chao
        estaNoChao = Physics2D.OverlapCircle(verificadorDechao.position, tamanhoDoRaioDeVerificacao, layerDoChao);

        // faz o jogador pular
        if(Input.GetButtonDown("Jump") && estaNoChao == true)
        {
            SFXManager.instance.somDoPulo.Play();
            oRigidbody2D.AddForce(new Vector2(0f, alturaDoPulo), ForceMode2D.Impulse);
        }

    
        // Toca a animacao do jogador Pulando
        if(estaNoChao == false && estaNaParede == false)
        {
            oAnimator.Play("jogador-pulando");
        }
    }
    // private void é um comando que priva a visualizacao na aba inspector da unity 6/ engine

    private void WallJump()
    {

        // verifica se o jogador esta encostando em uma parede
        estaNaParede = Physics2D.OverlapCircle(verificadorDeParede.position, tamanhoDoRaioDeVerificacao, layerDoChao);

        // Toca a animacao do jogador Deslizando na Parede
        if(estaNaParede == true && estaNoChao == false)
        {
             oAnimator.Play("jogador-deslizando-na-parede");
        }

        // Diz que o Jogador esta na parede e esta pulando
        if(Input.GetButtonDown("Jump") && estaNaParede == true && estaNoChao == false)
        {
             estaPulandoNaParede = true;
        }
        
        // Faz o jogador pular na Parede (ir na direcao oposta dela)
        if(estaPulandoNaParede == true)
        {
            if(indoParaDireita == true)
            {
                 oRigidbody2D.linearVelocity = new Vector2(-forcaXDoWallJump, forcaYDoWallJump);
            }
            else
            {
                 oRigidbody2D.linearVelocity = new Vector2(forcaXDoWallJump, forcaYDoWallJump);
            }
            
            // Diz para a Unity que o jogador saiu na parede (depois de x segundos)
            Invoke(nameof(DeixarEstarPulandoNaParedeComoFalso), 0.1f);
        }
    }

    private void DeixarEstarPulandoNaParedeComoFalso()
    {
        estaPulandoNaParede = false;
    }

    public void ImpulsionarJogador(float forcaDoImpulso)
    {
        oRigidbody2D.linearVelocity = new Vector2(oRigidbody2D.linearVelocity.x, 0f);
        oRigidbody2D.AddForce(new Vector2(0f, forcaDoImpulso), ForceMode2D.Impulse);
    }
}
