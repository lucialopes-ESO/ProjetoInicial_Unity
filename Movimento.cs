using UnityEngine;
//Classe para o movimento do player
public class Movimento : Personagem
{
    public float VelocidadeAndar = 3;
    public float VelocidadeRodar=30;
    public float VelocidadeSaltar = -2; //deve ser negativo
    public float _inputAndar;
    public float _inputRodar;

    public bool _inputSaltar;
    public bool _isgrounded;

    Vector3 _velocidade;

    CharacterController controller;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Start()
    {
        base.Start(); //executa função start da classe personagem
        controller = GetComponent<CharacterController>();
        if (controller == null)
            Debug.Log("Falta colocar o character controller no player");
    }

    // Update is called once per frame
    public override void Update()
    {
        base.Update();
        if (vida.is_dead) 
            { return; }

        //rotação
        _inputRodar=Sistema_Input.Instance.DeltaRatoX;
        transform.Rotate(transform.up * _inputRodar * VelocidadeRodar * Time.deltaTime);

        //movimento
        _inputAndar = Sistema_Input.Instance.EixoVertical;

        base.movimento = _inputAndar;
        Vector3 vetor3 = transform.forward*_inputAndar*VelocidadeAndar *Time.deltaTime;
        controller.Move(vetor3);

        //correr
        if (Sistema_Input.Instance.Correr == false)
            controller.Move(vetor3);
        else
        {
            controller.Move(vetor3 * 1.5f);
            base.movimento = 2;
        }

        
        //saltar e gravidade
        if (_isgrounded && Sistema_Input.Instance.Saltar)
        {
            _velocidade.y = Mathf.Sqrt(VelocidadeSaltar * Physics.gravity.y);
            base.saltar = true;
        }
        else
        {
            _velocidade += Physics.gravity * Time.deltaTime;
            base.saltar = false;
        }
        //saltar ou gravidade
        controller.Move(_velocidade* Time.deltaTime);

        //saber se o player tem os pés no chão
        _isgrounded = controller.isGrounded;

    }
}
