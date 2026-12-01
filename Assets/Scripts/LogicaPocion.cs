using UnityEngine;

public class LogicaPocion : MonoBehaviour
{
    [SerializeField] float[] vertidoIngrediente = new float[9];

    [SerializeField] LectorDatos lectorDatos;

    [SerializeField] float angMin = 15f;
    [SerializeField] float vertido;
    [SerializeField] float velMaxima = 20f; // 20% por segundo inclinando al máximo

    public int Llenado { get; private set; }


    private void Update()
    {
        if (lectorDatos.Frasco == 0) return;
        if (lectorDatos.Angulo < angMin) return;

        vertido = Mathf.InverseLerp(angMin, 90, lectorDatos.Angulo) * velMaxima * Time.deltaTime;

        vertidoIngrediente[lectorDatos.Frasco] += vertido;
    }

    public void CalcularLlenado()
    {

    }
}
