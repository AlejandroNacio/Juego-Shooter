using UnityEngine;
using UnityEngine.InputSystem;

public class Jugador : MonoBehaviour
{

    [Header("****Movimiento****")]
    private Vector2 inputMovimiento;
    public CharacterController characterController;
    public float velocidad = 5;
    private Vector3 movimientoActual;

    [Header("****Vista****")]
    private Vector2 inputVista;
    public Camera camara;
    private float rangoVisionArribaAbajo = 50f;
    private float rotacionVertical;

    [Header("****Disparo****")]
    public Transform puntoDisparo;
    public GameObject bala;
    public float fuerzaDisparo = 1500f;
    public float tasaDisparo = 0.5f;
    private float tiempoEntreDisparos = 0f;

    void Start()
    {

    }

    void Update()
    {
        GestionaMovimiento();
        GestionaRotacion();
    }

    private void OnMove(InputValue inputValue)
    {
        inputMovimiento = inputValue.Get<Vector2>();
    }

    private void GestionaMovimiento()
    {
        Vector3 direccionMundo = CalculaDireccionMundo();
        movimientoActual.x = direccionMundo.x * velocidad;
        movimientoActual.z = direccionMundo.z * velocidad;
        characterController.Move(movimientoActual * velocidad * Time.deltaTime);
    }

    private void OnLook(InputValue direccionRaton)
    {
        inputVista = direccionRaton.Get<Vector2>();
    }

    private void GestionaRotacion()
    {
        float rotacionRatonX = inputVista.x;
        float rotacionRatonY = inputVista.y;

        AplicaRotacionHorizontal(rotacionRatonX);
        AplicaRotacionVertical(rotacionRatonY);
    }

    private void AplicaRotacionHorizontal(float valorRotacion)
    {
        transform.Rotate(0, valorRotacion, 0);
    }

    private void AplicaRotacionVertical(float valorRotacion)
    {
        rotacionVertical = Mathf.Clamp(rotacionVertical - valorRotacion, -rangoVisionArribaAbajo, rangoVisionArribaAbajo);
        camara.transform.localRotation = Quaternion.Euler(rotacionVertical, 0, 0);
    }

    private Vector3 CalculaDireccionMundo()
    {
        Vector3 inputDirection = new Vector3(inputMovimiento.x, 0, inputMovimiento.y);
        Vector3 direccionMundo = transform.TransformDirection(inputDirection);
        return direccionMundo.normalized;
    }

    private void OnAttack(InputValue inputValue)
    {
        if (Time.time > tiempoEntreDisparos)
        {
            GameObject nuevaBala;
            nuevaBala = Instantiate(bala, puntoDisparo.position, puntoDisparo.rotation);
            nuevaBala.transform.Rotate(90, 0, 0);
            nuevaBala.GetComponent<Rigidbody>().AddForce(puntoDisparo.forward * fuerzaDisparo);

            tiempoEntreDisparos = Time.time + tasaDisparo;
            Destroy(nuevaBala, 2);
        }
    }
}
