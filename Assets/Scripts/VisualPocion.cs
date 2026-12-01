using UnityEngine;

public class VisualPocion : MonoBehaviour
{
    [SerializeField] LectorDatos lectorDatos;
    [SerializeField] LogicaPocion logicaPocion;

    [SerializeField] Transform pivoteFrasco;
    [SerializeField] Transform pivoteCaldero;

    [SerializeField] SpriteRenderer liquidoFrasco;
    [SerializeField] Color[] coloresIng = new Color[9];



    private void Update()
    {
        pivoteFrasco.rotation = Quaternion.Euler(0, 0, lectorDatos.Angulo);

        ElegirVisualPocion();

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
            liquidoFrasco.color = coloresIng[lectorDatos.Frasco];
        }
    }
}
