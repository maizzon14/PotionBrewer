using UnityEngine;

public class LogicaPocion : MonoBehaviour
{
    [SerializeField] float[] vertidoIngrediente = new float[9];

    [SerializeField] LectorDatos lectorDatos;

    [SerializeField] float angMin = 15f;
    [SerializeField] float vertido;
    [SerializeField] float velMaxima = 20f; // 20% por segundo inclinando al máximo

    [field:SerializeField] public float Llenado { get; private set; }

    [field: SerializeField] public ZonaPeligro ZonaActual { get; private set; }


    [SerializeField] Receta receta;

    [SerializeField] float margenDiana = 5f;
    [SerializeField] float margenExplosion = 15f;


    private void Update()
    {
        CalcularLlenado();

        if (Llenado >= 100)
        {
            return;
        }

        if (lectorDatos.Frasco == 0)
        {
            ZonaActual = ZonaPeligro.Seguro;
            return;
        }

        CalcularZona();

        if (lectorDatos.Angulo < angMin) return;

        vertido = Mathf.InverseLerp(angMin, 90, lectorDatos.Angulo) * velMaxima * Time.deltaTime;

        vertidoIngrediente[lectorDatos.Frasco] += vertido;

    }

    private void CalcularLlenado()
    {
        Llenado = 0;

        for(int i = 0; i < vertidoIngrediente.Length; i++)
        {
            Llenado += vertidoIngrediente[i];
        }
    }

    private float BuscarObjetivo(int numFrasco)
    {
        foreach(IngredienteReceta pareja in receta.ingredienteRecetas)
        {
            if(numFrasco == pareja.ingrediente.numIng)
            {
                return pareja.porcentaje;
            }
        }
        return 0;
    }

    private void CalcularZona()
    {
        float vertidoActual = vertidoIngrediente[lectorDatos.Frasco];
        float objetivoActual = BuscarObjetivo(lectorDatos.Frasco);

        if (vertidoActual >= objetivoActual + margenExplosion) ZonaActual = ZonaPeligro.Explosion;
        else if (vertidoActual >= objetivoActual + margenDiana) ZonaActual = ZonaPeligro.Aviso;
        else if (vertidoActual >= objetivoActual - margenDiana) ZonaActual = ZonaPeligro.Diana;
        else ZonaActual = ZonaPeligro.Seguro;
    }
}

public enum ZonaPeligro {Seguro, Diana, Aviso, Explosion}