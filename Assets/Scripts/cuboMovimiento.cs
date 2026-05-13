using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cuboMovimiento : MonoBehaviour
{
    public float speed = 10;
    public float numeroAleatorio;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(0, -speed * Time.deltaTime, 0 );
    }

    void OnCollisionEnter(Collision col) {
        if(col.gameObject.name == "PLANO") {
           float[] posiciones = {-5f, 0, 5f};
            numeroAleatorio = posiciones[Random.Range(0, posiciones.Length)];
            transform.position = new Vector3(numeroAleatorio, 11, 0);
            transform.rotation = Quaternion.Euler(0, 0, 0);
            speed = speed+0.50f;
        }  if (col.gameObject.CompareTag("Player")) {
            speed = 0;
            transform.position = new Vector3(0, 11, 0);
        } 
    }
    
}
