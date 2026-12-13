using UnityEngine;
using UnityEngine.InputSystem;

public class SimuladorArduino : MonoBehaviour
{
    MoverFrasco moverFrasco;
    [SerializeField] float direccion; //esto luego lo quito q es pa debuggear
    [SerializeField] float angulo;
    [SerializeField] float velocidadGiro;
    [SerializeField] int frasco;
    InputAction[] inputsIngredientes = new InputAction[9];

    [SerializeField] float intervalo = 0.05f;
    [SerializeField] float contador;
    [SerializeField] LectorDatos lectorDatos;

    public string DatosArduino { get; private set; }

    private void Awake()
    {
        moverFrasco = new MoverFrasco();
        moverFrasco.Enable();

        inputsIngredientes[0] = moverFrasco.Frasco.Ing0;
        inputsIngredientes[1] = moverFrasco.Frasco.Ing1;
        inputsIngredientes[2] = moverFrasco.Frasco.Ing2;
        inputsIngredientes[3] = moverFrasco.Frasco.Ing3;
        inputsIngredientes[4] = moverFrasco.Frasco.Ing4;
        inputsIngredientes[5] = moverFrasco.Frasco.Ing5;
        inputsIngredientes[6] = moverFrasco.Frasco.Ing6;
        inputsIngredientes[7] = moverFrasco.Frasco.Ing7;
        inputsIngredientes[8] = moverFrasco.Frasco.Ing8;
    }

    private void Update()
    {
        CalculateAngle();

        CalculateIngredient();

        PrintVariables();
    }

    void PrintVariables()
    {
        contador += Time.deltaTime;

        if(contador > intervalo)
        {
            DatosArduino = ($"FRASCO:{frasco};ANG:{Mathf.RoundToInt(angulo)}");
            lectorDatos.ProcesarLinea(DatosArduino);
            contador -= intervalo;
        }
    }

    public void CalculateAngle()
    {
        direccion = moverFrasco.Frasco.Rotate.ReadValue<float>();

        angulo = Mathf.Clamp(angulo + (direccion * velocidadGiro * Time.deltaTime), -90, 90);

    }

    public void CalculateIngredient()
    {
        for (int i = 0; i < inputsIngredientes.Length; i++)
        {
            if (inputsIngredientes[i].WasPressedThisFrame())
            {
                frasco = i;
            }
        }
    }

    private void OnDestroy()
    {
        moverFrasco.Disable();
        moverFrasco.Dispose();
    }
}
