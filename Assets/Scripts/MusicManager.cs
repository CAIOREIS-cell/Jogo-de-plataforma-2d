using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager instance;

    public AudioSource musicaDeFundo;

    void Awake()
    {
        // Serve para destruir um GameObjecet que se duplica quando se inicia um novo nivel/fase
        DontDestroyOnLoad(this.gameObject);

        //verifica se ja possui um MusicManager na fase/cena. 
        if(instance != null)
        {
            //Se ja existe a Unity destrói a duplicata
            Destroy(this.gameObject);
        }
        else 
        {
            //se o GAmeObject n existir n acontece nada
            instance = this;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        musicaDeFundo.Play();
    }

}
