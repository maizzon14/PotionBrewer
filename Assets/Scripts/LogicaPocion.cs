using UnityEngine;

public enum ZonaPeligro { Seguro, Diana, Aviso, Explosion }
public enum ResultadoPocion { EnCurso, Aprobada, Suspendida }

public class LogicaPocion : MonoBehaviour
{
    [SerializeField] float[] vertidoIngrediente = new float[9];

    [SerializeField] LectorDatos lectorDatos;

    [SerializeField] float angMin = 15f;
    [SerializeField] float vertido;
    [SerializeField] float velMaxima = 20f; // 20% por segundo inclinando al máximo

    [field:SerializeField] public float Llenado { get; private set; }

    [field: SerializeField] public ZonaPeligro ZonaActual { get; private set; }
    [field: SerializeField] public bool HaExplotado { get; private set; }

    [field: SerializeField] public ResultadoPocion ResultadoFinal { get; private set; }
    [field: SerializeField] public float NotaPocionFinal { get; private set; }


    [field: SerializeField] public Receta RecetaActual { get; private set; }

    [SerializeField] float margenDiana = 5f;
    [SerializeField] float margenExplosion = 15f;

    [SerializeField] float margenNotaCero = 20f;
    [SerializeField] float notaAprobar = 5f;


    private void Update()
    {
        if (HaExplotado) return;

        CalcularLlenado();

        if (Llenado >= 100)
        {
            if(ResultadoFinal == ResultadoPocion.EnCurso) CalcularNota();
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

    public void EmpezarPocion(Receta nuevaReceta)
    {
        RecetaActual = nuevaReceta;
        HaExplotado = false;
        ResultadoFinal = ResultadoPocion.EnCurso;
        NotaPocionFinal = 0f;
        Llenado = 0f;
        ZonaActual = ZonaPeligro.Seguro;

        for(int i = 0; i < vertidoIngrediente.Length; i++)
        {
            vertidoIngrediente[i] = 0;
        }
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
        foreach(IngredienteReceta pareja in RecetaActual.ingredienteRecetas)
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

        if (vertidoActual >= objetivoActual + margenExplosion)
        {
            HaExplotado = true;
            ResultadoFinal = ResultadoPocion.Suspendida;
            ZonaActual = ZonaPeligro.Explosion;
        }
        else if (vertidoActual >= objetivoActual + margenDiana) ZonaActual = ZonaPeligro.Aviso;
        else if (vertidoActual >= objetivoActual - margenDiana) ZonaActual = ZonaPeligro.Diana;
        else ZonaActual = ZonaPeligro.Seguro;
    }

    private void CalcularNota()
    {
        float sumaNotas = 0;
        bool algunIngSuspendido = false;

        foreach(IngredienteReceta pareja in RecetaActual.ingredienteRecetas)
        {
            float objetivoFinal = pareja.porcentaje;
            float vertidoIng = vertidoIngrediente[pareja.ingrediente.numIng];
            float distancia = Mathf.Abs(objetivoFinal - vertidoIng);

            float progresoHaciaCero = Mathf.InverseLerp(margenDiana, margenNotaCero, distancia);
            float notaIngrediente = (1 - progresoHaciaCero) * 10;

            sumaNotas += notaIngrediente;
            if (notaIngrediente <= 0) algunIngSuspendido = true;
        }

        NotaPocionFinal = sumaNotas / RecetaActual.ingredienteRecetas.Length;

        if (algunIngSuspendido || NotaPocionFinal < notaAprobar) ResultadoFinal = ResultadoPocion.Suspendida;
        else ResultadoFinal = ResultadoPocion.Aprobada;
    }

    
}