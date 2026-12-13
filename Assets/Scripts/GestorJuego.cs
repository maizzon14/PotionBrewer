using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class GestorJuego : MonoBehaviour
{
    [SerializeField] LogicaPocion logicaPocion;
    [SerializeField] VisualPocion visualPocion;
    [SerializeField] Receta[] pociones = new Receta[5];
    List<Receta> pocionesPendientes;

    [SerializeField] float pausaEntrePociones = 3f;
    float temporizador;
    public bool PartidaTerminada { get; private set; }
    public bool HaGanado { get; private set; }


    private void Start()
    {
        pocionesPendientes = new List<Receta>(pociones);

        SiguientePocion();
    }

    private void Update()
    {
        if (PartidaTerminada) return;

        if(logicaPocion.ResultadoFinal == ResultadoPocion.Suspendida)
        {
            PartidaTerminada = true;
            Debug.Log("Has perdido");
            return;
        }

        if(logicaPocion.ResultadoFinal == ResultadoPocion.Aprobada)
        {
            temporizador += Time.deltaTime;

            if (temporizador < pausaEntrePociones) return;

            temporizador = 0;

            if(pocionesPendientes.Count == 0)
            {
                PartidaTerminada = true;
                HaGanado = true;
                Debug.Log("Has ganado");
            }
            else
            {
                SiguientePocion();
            }
        }
    }

    private void SiguientePocion()
    {
        int posRandom = Random.Range(0, pocionesPendientes.Count);
        Receta recetaElegida = pocionesPendientes[posRandom];
        pocionesPendientes.RemoveAt(posRandom);
        logicaPocion.EmpezarPocion(recetaElegida);
        visualPocion.PrepararPocion();

        Debug.Log($"La pocion es: {recetaElegida.nombreReceta}");
    }

    public void Reiniciar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
