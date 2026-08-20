using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class colotavel : MonoBehaviour
{

    // se esta criando uma variavel use a primeira letra maiuscula
    public GameObject efeitoDeExplosao;

    // OnTriggerEnter2D e chamado sempre que alguma coisa colide com nosso trigger
    void OnTriggerEnter2D(Collider2D other)
    {
        // quando ocorrer a colidsao indentificar se e o jogador
        if(other.gameObject. CompareTag("Player"))
        {
            SFXManager.instance.somDaColeta.Play();
            // instantiate expalna alguma coisa na nossa cena
            Instantiate(efeitoDeExplosao, transform.position, transform.rotation);
            // se for o jogador, o gameObject vai se auto destruir
            Destroy(this.gameObject);
        }
    }
}
