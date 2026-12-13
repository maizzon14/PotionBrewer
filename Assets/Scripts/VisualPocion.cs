using UnityEngine;
using TMPro;
public class VisualPocion : MonoBehaviour
{
    [SerializeField] LectorDatos lectorDatos;
    [SerializeField] LogicaPocion logicaPocion;

    [SerializeField] Transform pivoteFrasco;
    [SerializeField] Transform pivoteCaldero;
    [SerializeField] Transform pivoteBarraPorcentajes;

    [SerializeField] SpriteRenderer liquidoFrasco;
    [SerializeField] Ingrediente[] ingredientes = new Ingrediente[9];
    [SerializeField] float transparenciaLiquido = 0.8f;
    [SerializeField] GameObject objetoExplosion;
    [SerializeField] Transform prefabBloqueBarra;
    [SerializeField] Transform textosBarra;

    [Header("Ing Sprites Settings")]
    [SerializeField] SpriteRenderer[] ingCirculos = new SpriteRenderer[3];
    [SerializeField] SpriteRenderer[] ingSprites = new SpriteRenderer[3];
    [SerializeField] GameObject[] ingHalos = new GameObject[3];
    [SerializeField] TMP_Text[] ingTexts = new TMP_Text[3];

    public void PrepararPocion()
    {
        foreach (Transform t in pivoteBarraPorcentajes)
        {
            Destroy(t.gameObject);
        }

        foreach (Transform t in textosBarra)
        {
            Destroy(t.gameObject);
        }

        GenerarBarra();
        PintarCirculos();
    }

    private void Update()
    {
        objetoExplosion.SetActive(logicaPocion.HaExplotado);

        pivoteFrasco.rotation = Quaternion.Euler(0, 0, lectorDatos.Angulo);

        ElegirVisualPocion();
        ResaltarHalo();

        pivoteCaldero.localScale = new Vector3(1, logicaPocion.Llenado / 100, 1);
    }

    private void ElegirVisualPocion()
    {
        if (lectorDatos.Frasco == 0)
        {
            liquidoFrasco.enabled = false;
        }
        else
        {
            liquidoFrasco.enabled = true;
            Color colorLiquido = ingredientes[lectorDatos.Frasco].colorIng;
            colorLiquido.a = transparenciaLiquido;
            liquidoFrasco.color = colorLiquido;
        }
    }

    private void GenerarBarra()
    {
        float pctjAcumulado = 0f;

        foreach (IngredienteReceta pareja in logicaPocion.RecetaActual.ingredienteRecetas)
        {
            Transform bloqueBarra = Instantiate(prefabBloqueBarra, pivoteBarraPorcentajes);
            bloqueBarra.localPosition = new Vector3(0, pctjAcumulado / 100, 0);
            bloqueBarra.localScale = new Vector3(1, pareja.porcentaje / 100, 1);

            SpriteRenderer spriteBloque = bloqueBarra.GetComponentInChildren<SpriteRenderer>();
            TMP_Text textoBloque = bloqueBarra.GetComponentInChildren<TMP_Text>();

            textoBloque.text = pareja.porcentaje + "%";
            textoBloque.transform.SetParent(textosBarra, true);
            textoBloque.transform.localScale = Vector3.one;

            spriteBloque.color = pareja.ingrediente.colorIng;

            pctjAcumulado += pareja.porcentaje;
        }
    }

    private void PintarCirculos()
    {
        for(int i = 0; i < logicaPocion.RecetaActual.ingredienteRecetas.Length; i++)
        {
            IngredienteReceta pareja = logicaPocion.RecetaActual.ingredienteRecetas[i];

            ingCirculos[i].color = pareja.ingrediente.colorIng;
            ingSprites[i].sprite = pareja.ingrediente.spriteIng;
            ingTexts[i].text = pareja.ingrediente.nombreIng;
        }
    }

    private void ResaltarHalo()
    {
        for (int i = 0; i < logicaPocion.RecetaActual.ingredienteRecetas.Length; i++)
        {
            IngredienteReceta pareja = logicaPocion.RecetaActual.ingredienteRecetas[i];

            ingHalos[i].SetActive(lectorDatos.Frasco == pareja.ingrediente.numIng);
        }
    }
}
