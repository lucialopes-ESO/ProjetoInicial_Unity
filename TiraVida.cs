using UnityEngine;
//Tira vida ao player
public class TiraVida : MonoBehaviour
{
    public int ValorPerdeVida = 10;
    public float IntervaloPerdeVida = 1;
    public string IgnoraTags = "";
    float ProximoIntervalo=0;


    private void OnCollisionEnter(Collision collision)
    {
        ProcessaColisao(collision.gameObject);
    }

    private void OnCollisionExit(Collision collision)
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        ProcessaColisao(other.gameObject);
    }

    private void OnTriggerStay(Collider other)
    {
        ProcessaColisao(other.gameObject);
    }

    private void OnCollisionStay(Collision collision)
    {
        ProcessaColisao(collision.gameObject);
    }

    void ProcessaColisao(GameObject quemcolidiu)
    {
        //Debug.Log("Colisão");

        //verificar se já passou o intervalo para não perder a vida muito depressa
        if(Time.time<ProximoIntervalo)
            return;

        //Ver se é uma tag a ignorar
        if(IgnoraTags.Contains(quemcolidiu.tag))
            return ;

        var vida = quemcolidiu.GetComponent<Vida>();
        if (vida != null)
        {
            vida.perde_vida (ValorPerdeVida);
            ProximoIntervalo += Time.time + IntervaloPerdeVida;
        }
    }

}
