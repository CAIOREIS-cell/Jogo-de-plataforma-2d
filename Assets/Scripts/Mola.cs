using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mola : MonoBehaviour
{
    [Header("Referencias")]
    private Animator oAnimator;

    public float forcaDaMola;

    void Awake()
    {
        oAnimator = GetComponent <Animator>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            SFXManager.instance.somDoPulo.Play();
            oAnimator.Play("animacao-da-mola-subindo");
            other.gameObject.GetComponent<MovimetoDoJogador>().ImpulsionarJogador(forcaDaMola);
        }
    }
}
