using UnityEngine;
using UnityEngine.AI;

public class PersonagemNPC : Personagem
{
    public bool Inimigo = true;
    public Transform[] Pontos;
    public int ProximoPonto = 0;
    public float Velocidade = 3;
    public float DistanciaMinima = 1;
    public float DistanciaAtaca = 1;
    public int ValorTiraVida = 10;
    public float DistanciaVisao = 50;
    public float AnguloVisao = 90;
    public Transform Olhos;
    public GameObject Player;
    public float TempoEspera = 5;
    public float TempoAEspera = 0;
    public float IntervaloAtacar = 5;
    public float IntervaloAtual = 0;
    NavMeshAgent _agente;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Start()
    {
        base.Start();
        Player = GameObject.FindGameObjectWithTag("Player");
        if (Player == null)
        {
            Debug.Log("Não encontrei o Player");
        }
        _agente=GetComponent<NavMeshAgent>();
        TempoAEspera = TempoEspera;

    }

    void Estado_Morto()
    {
        _agente.isStopped = true;
        _agente.speed = 0;
        _agente.velocity = Vector3.zero;
        //Estado = NPCEstados.Morto;
        base.movimento = 0;
    }

    void Estado_Idle()
    {
        _agente.isStopped = true;
        _agente.speed = 0;
        _agente.velocity = Vector3.zero;
        Estado = NPCEstados.Idle;
        base.movimento = 0;
    }

    void Estado_Patrulha()
    {
        if(Pontos.Length==0)
        {
            Estado = NPCEstados.Idle;
            return;
        }
        if (_agente.isOnNavMesh)
        {
            _agente.isStopped = false;
        }
        _agente.speed = Velocidade;
        //verificar se pode passar para o próximo ponto
        if(Vector3.Distance(transform.position, Pontos[ProximoPonto].position)<DistanciaMinima )
        {
            //Se só tiver um ponto passa para estado idle - criança
            if(Pontos.Length==1)
            {
                Estado_Idle();
                return;
            }
            //Passar para o próximo ponto
            ProximoPonto++;
            if (ProximoPonto >= Pontos.Length)
            {
                ProximoPonto = 0;
            }
        }
        //definir o ponto para onde se move
        _agente.SetDestination(Pontos[ProximoPonto].position);
        //definir a animação de andar
        base.movimento = 1;
    }
    void Estado_Atacar()
    {
        _agente.speed=Velocidade*1.5f;
        
        //rodar para o player ignorando o y do player
        Vector3 OlharPara=new Vector3(Player.transform.position.x,transform.position.y,Player.transform.position.z);
        transform.LookAt (OlharPara);
        //atacar?
        if (Vector3.Distance(transform.position, Player.transform.position) < DistanciaAtaca)
        {
            //Atacar
            _agente.isStopped=true;
            _agente.velocity = Vector3.zero;
            base.movimento = 0;
            if (Time.time>IntervaloAtual)
            {
                IntervaloAtual= Time.time + IntervaloAtacar;
                Player.GetComponent<Vida>().perde_vida(ValorTiraVida);
                
                base.atacar=true;
            }
        }
        else
        {
            _agente.isStopped=false;
            _agente.SetDestination(Player.transform.position);
            base.movimento = 2;
        }

    }

    bool VePlayer()
    {
        if(Vector3.Distance(transform.position, Player.transform.position)>DistanciaVisao)
        {
            return false;
        }
        return Utils.CanYouSeeThis(Olhos, Player.transform, "Player", AnguloVisao, DistanciaVisao);
       

    }

    // Update is called once per frame
    public override void Update()
    {
        if(_agente==null)
        {
            Debug.Log("Falta o NavMEshAgent!");
            return;
        }
        base.Update();
        if (vida != null && vida.is_dead)
        {
            Estado_Morto();
            return;
        }
        
        switch(Estado)
        {
            case NPCEstados.Idle:
                Estado_Idle();
                if (Inimigo && VePlayer())
                    Estado = NPCEstados.Atacar;
                break;
            case NPCEstados.Patrulha:
                Estado_Patrulha();
                if (Inimigo && VePlayer())
                    Estado = NPCEstados.Atacar;
                break;
            case NPCEstados.Atacar:

                if (Inimigo == false)
                {
                    Estado = NPCEstados.Patrulha;
                    return;
                }
                if (VePlayer())
                {
                    Estado_Atacar();
                    TempoAEspera = TempoEspera;
                }
                else
                {
                    TempoAEspera -= Time.deltaTime;
                    if (TempoAEspera < 0)
                    {
                        Estado = NPCEstados.Patrulha;
                        TempoAEspera = TempoEspera;
                    }                   
                }
                break;
        }
    }
}
