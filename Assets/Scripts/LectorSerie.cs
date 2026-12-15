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

    string textoRecibido = "";


    private void Start()
    {
        simuladorArduino.enabled = !usarArduino;

        if (!usarArduino) return;

        try
        {
            puerto = new SerialPort(nombrePuerto, velocidad);
            puerto.ReadTimeout = 10;
            puerto.DtrEnable = true;
            puerto.RtsEnable = true;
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


        if (puerto.BytesToRead > 0)
        {
            textoRecibido += puerto.ReadExisting();
            string[] lineas = textoRecibido.Split('\n');
            for (int i = 0; i < lineas.Length - 1; i++)
            {
                lectorDatos.ProcesarLinea(lineas[i]);
            }
            textoRecibido = lineas[lineas.Length - 1];
        }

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
