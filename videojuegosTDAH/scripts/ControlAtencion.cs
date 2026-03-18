using UnityEngine;

public class ControlAtencion : MonoBehaviour
{
    public float atencion = 100f;

    void Update()
    {
        atencion -= Time.deltaTime * 2;

        if (atencion < 50)
        {
            Debug.Log("El jugador está perdiendo atención");
        }
    }
}