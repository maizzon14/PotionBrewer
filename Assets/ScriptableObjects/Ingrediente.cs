using UnityEngine;

[CreateAssetMenu(fileName = "Ingrediente", menuName = "Scriptable Objects/Ingrediente")]
public class Ingrediente : ScriptableObject
{
    public string nombreIng;
    public Color colorIng;
    public int numIng;
    public Sprite spriteIng;
}
