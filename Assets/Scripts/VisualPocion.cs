using UnityEngine;

public class VisualPocion : MonoBehaviour
{
    [SerializeField] LectorDatos lectorDatos;

    [SerializeField] Transform pivoteFrasco;
    [SerializeField] Transform pivoteCaldero;

    [SerializeField] [Range(0, 100)] float llenadoCaldero;

    [SerializeField] SpriteRenderer liquidoFrasco;
    [SerializeField] Color[] coloresIng = new Color[9];



    private void Update()
    {
        pivoteFrasco.rotation = Quaternion.Euler(0, 0, -lectorDatos.Angulo);

        ElegirVisualPocion();

        pivoteCaldero.localScale = new Vector3(1, llenadoCaldero / 100, 1);
    }

    public void ElegirVisualPocion()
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
