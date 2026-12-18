using UnityEngine;
using System.Collections; 

public class ModoAutomatico : MonoBehaviour
{
    //Bloque de variables
    public GameObject[] BloquesColores;

    public float tiempoEspera = 2.5f;
    public bool flag;
    private Coroutine miCorrutina;

    //Corrutina
    private IEnumerator CorrutinaRotarAutomatico()
    {

        while (true)
        {

            CambiarARojo();
            yield return new WaitForSeconds(tiempoEspera);
            CambiarAAmarillo();
            yield return new WaitForSeconds(tiempoEspera);
            CambiarAVerde();
            yield return new WaitForSeconds(tiempoEspera);
        }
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

    if (miCorrutina != null)
     {    
            StopCoroutine(miCorrutina);
            miCorrutina = null;

        }

        flag = false;        
   
    }

    public void CambiarARojo()
    {
       
        BloquesColores[0].SetActive(true);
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