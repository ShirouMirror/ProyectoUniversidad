using UnityEngine;

public class SistemaPuntos : MonoBehaviour
{
    public int puntos = 0;

    public void SumarPuntos(int cantidad)
    {
        puntos += cantidad;
        Debug.Log("Puntos: " + puntos);
    }
}