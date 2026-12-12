using UnityEngine;
using System.Collections.Generic;

public class GestorJuego : MonoBehaviour
{
    [SerializeField] LogicaPocion logicaPocion;
    [SerializeField] VisualPocion visualPocion;
    [SerializeField] Receta[] pociones = new Receta[5];
    List<Receta> pocionesPendientes;

    private void Start()
    {
        pocionesPendientes = new List<Receta>(pociones);

        SiguientePocion();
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
}
