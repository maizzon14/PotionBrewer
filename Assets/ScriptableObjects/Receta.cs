using UnityEngine;

[CreateAssetMenu(fileName = "Receta", menuName = "Scriptable Objects/Receta")]
public class Receta : ScriptableObject
{
    public IngredienteReceta[] ingredienteRecetas;
    public string nombreReceta;
}

[System.Serializable]
public class IngredienteReceta
{
    public Ingrediente ingrediente;
    [Range(0, 100)] public float porcentaje;
}
