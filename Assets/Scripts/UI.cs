using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UI : MonoBehaviour
{
    public TextMeshProUGUI textoCronometro; 
    public float tiempoTranscurrido;

    // Start is called before the first frame update
    void Start()
    {
        GameObject objetoTexto = GameObject.Find("Texto");
        textoCronometro = objetoTexto.GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
         if (textoCronometro == null) return;

        // Incrementa el tiempo en segundos
        tiempoTranscurrido += Time.deltaTime;

        // Calcula las décimas de segundo (valores del 0 al 9)
        int decimas = Mathf.FloorToInt((tiempoTranscurrido % 1f) * 100f);

        // Muestra el total de segundos enteros y la décima correspondiente
        textoCronometro.text = string.Format("{00:00}.{1}", Mathf.FloorToInt(tiempoTranscurrido), decimas);
    }
}
