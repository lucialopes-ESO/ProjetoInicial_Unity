using Unity.AppUI.UI;
using UnityEngine;

public class Vida : MonoBehaviour
{
    public int max_vida = 100;
    public int vida_atual=0;
    public bool is_dead = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        vida_atual = max_vida;
    }

    public void perde_vida(int valor)
    {
        vida_atual-=valor;
        if(vida_atual < 0)
        {  
            vida_atual = 0; 
            is_dead=true;
        }
    }

    public void ganha_vida(int valor)
    {
        vida_atual += valor;
        if(vida_atual >max_vida)
            vida_atual=max_vida;
    }
}
