using UnityEngine;
using UnityEngine.InputSystem;

public class Sistema_Input : MonoBehaviour
{
    public InputSystem_Actions inputActions;

    public static Sistema_Input Instance ;

    //guardar os dados de input do jogador
    public float EixoHorizontal; //-1(esquerdo), 0(parado) ou 1(direito)
    public float EixoVertical;
    public float DeltaRatoX; //Distância do rato no eixo X
    public float DeltaRatoY;  //Distância do rato no eixo Y
    public bool Correr;
    public bool Saltar;
    public bool Interact;
    public bool TeclaEsc;
    public bool Atacar;


    //acontece uma vez antes do start
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy (this);
            return;
        }
        //criar uma instância
        Instance = this;
        inputActions = new InputSystem_Actions();  //objeto para ler o input 
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    //quando um objeto é ativado é despoletado o evento OnEnable
    private void OnEnable()
    {
        inputActions.Enable(); //a partir deste momento o input fica ativo e lê as teclas do utilizador
    }

    //quando um objeto é desativado
    private void OnDisable()
    {
        inputActions.Disable();
    }

    //quando o objeto é destruído
    private void OnDestroy()
    {
        Instance= null;
    }

    //vamos fazer uma função para ler cada uma destas ações
    //ler o movimento
    public void LerMovimento()
    {
        Vector2 movimento = inputActions.Player.Move.ReadValue<Vector2>();
        EixoHorizontal = movimento.x;
        EixoVertical = movimento.y;
    }

    //ler o movimento do rato
    public void LerRato()
    {
        Vector2 movimento = inputActions.Player.Look.ReadValue<Vector2>();
        DeltaRatoX = movimento.x;
        DeltaRatoY= movimento.y;
    }

    //ler o correr
    public void LerCorrer()
    {
        //ler o estado da tecla sem saber quando carregou
        if (inputActions.Player.Sprint.ReadValue<float>()>0)
            Correr = true;
        else
            Correr = false;        
    }

    //ler o saltar
    public void LerSaltar()
    {
        //ler o estado da tecla mas só executa se carregou na tecla na frame atual
        Saltar = inputActions.Player.Jump.triggered;        
    }

    //ler o interact
    public void LerIntercat()
    {
        //ler o estado da tecla mas só executa se carregou na tecla na frame atual
        Interact = inputActions.Player.Interact.triggered;
    }

    //ler o Esc
    public void LerEsc()
    {
        //ler o estado da tecla mas só executa se carregou na tecla na frame atual
         TeclaEsc = inputActions.Player.Escape.triggered;
    }

    //ler o atacar
    public void LerAtacar()
    {
        //ler o estado da tecla mas só executa se carregou na tecla na frame atual
        Atacar = inputActions.Player.Attack.triggered;
    }

    // Update is called once per frame
    void Update()
    {
        LerMovimento();
        LerRato();
        LerCorrer();
        LerSaltar();
        LerIntercat();
        LerEsc();
        LerAtacar();
    }
}
