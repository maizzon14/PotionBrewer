using UnityEngine;

public class LectorDatos : MonoBehaviour
{
    public int Frasco { get; private set; }
    public int Angulo { get; private set; }

    public void ProcesarLinea(string linea)
    {
        string[] primerCorte = linea.Split(';');

        foreach(string p in primerCorte)
        {
            string[] segCorte = p.Split(':');
            
            if(segCorte.Length < 2)
            {
                continue;
            }

            switch (segCorte[0])
            {
                case "FRASCO":
                    if (int.TryParse(segCorte[1], out int resultadoFra))
                    {
                        Frasco = resultadoFra;
                    }
                    break;
                case "ANG":
                    if (int.TryParse(segCorte[1], out int resultadoAng))
                    {
                        Angulo = resultadoAng;
                    }
                    break;
                default:
                    break;
            }
        }
        Debug.Log($"FRASCO:{Frasco};ANGULO:{Angulo}");
    }
}
