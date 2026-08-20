using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuDoJogo : MonoBehaviour
{

   public string nomeDaPrimeiraFase;
   
   public GameObject painelDoMenuInicial, painelDaTelaDeCreditos;

   public void CarregarJogo()
   {
      SceneManager.LoadScene(nomeDaPrimeiraFase);
   }

   public void AtivarPainelDoMenuInicial()
   {
      painelDaTelaDeCreditos.SetActive(false);
      painelDoMenuInicial.SetActive(true);
   }

   public void AtivarPainelDaTelaDeCreditos()
   {
      painelDoMenuInicial.SetActive(false);
      painelDaTelaDeCreditos.SetActive(true);
   }

   public void SairDoJogo()
   {
    //DEbug.Log serve para enviar uma mensagem na aba console, jogador esta encostando no chão/pulando, essas coisas
      Debug.Log("Saiu do Jogo");
      Application.Quit();
   }
}

