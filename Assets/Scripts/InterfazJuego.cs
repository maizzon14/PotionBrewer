using UnityEngine;
using TMPro;

public class InterfazJuego : MonoBehaviour
{
    [SerializeField] LogicaPocion logicaPocion;
    [SerializeField] GestorJuego gestorJuego;
    [SerializeField] TMP_Text textoNombre;
    [SerializeField] TMP_Text textoResultado;
    [SerializeField] GameObject panelResultado;
    [SerializeField] GameObject panelVictoria;
    [SerializeField] GameObject panelDerrota;

    private void Update()
    {
        textoNombre.text = logicaPocion.RecetaActual.nombreReceta;

        panelResultado.SetActive(logicaPocion.ResultadoFinal != ResultadoPocion.EnCurso && !gestorJuego.HaGanado);

        if(logicaPocion.ResultadoFinal == ResultadoPocion.Aprobada)
        {
            textoResultado.text = "Has aprobado con un " + logicaPocion.NotaPocionFinal.ToString("0.0") + "!";
        }
        else if (logicaPocion.HaExplotado)
        {
            textoResultado.text = "Ha explotado...";
        }
        else
        {
            textoResultado.text = "Has suspendido con un " + logicaPocion.NotaPocionFinal.ToString("0.0") + "...";
        }

        panelVictoria.SetActive(gestorJuego.PartidaTerminada && gestorJuego.HaGanado);
        panelDerrota.SetActive(gestorJuego.PartidaTerminada && !gestorJuego.HaGanado);
    }
}
