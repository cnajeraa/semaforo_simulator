using UnityEngine;
using System.Collections; 

public class ModoAutomatico : MonoBehaviour
{
    //Bloque de variables
    public GameObject[] BloquesColores;
    public bool flag;
    private Coroutine miCorrutina;

    //Corrutina
    private IEnumerator CorrutinaRotarAutomatico()
    {
        CambiarARojo();
        yield return new WaitForSeconds(2.5f);
        CambiarAAmarillo();
        yield return new WaitForSeconds(2.5f);
        CambiarAVerde();
        yield return new WaitForSeconds(2.5f);
        RotarAutomatico();
    }
    //funcion que llama a la corrutina
    public void RotarAutomatico()
    {
        //compruebo el flag
        if (flag == false)
        {
            //cambio el flag para evitar entradas permitidas
            flag = true;
            miCorrutina = StartCoroutine(CorrutinaRotarAutomatico());
        }
    }

    public void DetenerModoAutomatico()
    { 
        //Detener todas las corrutinas que esten activas 
        StopAllCoroutines();

    }

    public void DetenerUnaCorrutina()
    {
        //Detener en concreto la corrutina que se llama miCorrutina
        StopCoroutine(miCorrutina);
        //Buena prácitca, vacío la variable de la corrutina
        miCorrutina = null; 
    }


    public void CambiarARojo()
    {
        //Enciende el indice 0 del array de bloque, que es el rojo
        BloquesColores[0].SetActive(true);
        //Apoyo los indices 1 y 2 del array de bloques, que son el amarillo y el verde
        BloquesColores[1].SetActive(false);
        BloquesColores[2].SetActive(false);
    }
    public void CambiarAAmarillo()
    {
        BloquesColores[0].SetActive(false);
        BloquesColores[1].SetActive(true);
        BloquesColores[2].SetActive(false);
    }
    public void CambiarAVerde()
    {
        BloquesColores[0].SetActive(false);
        BloquesColores[1].SetActive(false);
        BloquesColores[2].SetActive(true);
    }
}