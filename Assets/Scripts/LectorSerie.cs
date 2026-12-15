using UnityEngine;
using System.IO.Ports;

public class LectorSerie : MonoBehaviour
{
    [SerializeField] bool usarArduino;
    [SerializeField] string nombrePuerto = "COM3";
    [SerializeField] int velocidad = 115200;
    [SerializeField] float intervaloEnvio = 0.1f;
    [SerializeField] float contador;
    [SerializeField] LectorDatos lectorDatos;
    [SerializeField] LogicaPocion logicaPocion;
    [SerializeField] SimuladorArduino simuladorArduino;
    SerialPort puerto;


    private void Start()
    {
        simuladorArduino.enabled = !usarArduino;

        if (!usarArduino) return;

        try
        {
            puerto = new SerialPort(nombrePuerto, velocidad);
            puerto.ReadTimeout = 10;
            puerto.DtrEnable = true;
            puerto.Open();
        }
        catch (System.Exception e)
        {
            Debug.LogError("No se pudo abrir el puerto: " + e.Message);
            simuladorArduino.enabled = true;
            puerto = null;
        }
    }

    private void Update()
    {
        if (puerto == null || !puerto.IsOpen) return;

        try
        {
            while(true)
            {
                string linea = puerto.ReadLine();
                lectorDatos.ProcesarLinea(linea);
            }
        }
        catch (System.TimeoutException) { }

        contador += Time.deltaTime;
        if(contador > intervaloEnvio)
        {
            contador -= intervaloEnvio;
            puerto.WriteLine($"Z:{(int)logicaPocion.ZonaActual};L:" +
                $"{Mathf.RoundToInt(logicaPocion.Llenado)};R:{(int)logicaPocion.ResultadoFinal}");

        }
    }

    private void OnDestroy()
    {
        if (puerto != null && puerto.IsOpen) puerto.Close();
    }
}
