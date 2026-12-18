using UnityEngine;

public class ModoManual : MonoBehaviour
{
   
    public ModoAutomatico modoAutomatico;

    public GameObject botonRojo;
    public GameObject botonAmarillo;
    public GameObject botonVerde;

    private void Start()
    {
        
        OcultarBotones();
    }

    
    public void ActivarModoManual()
    {
        //Detengo el modo automático
        modoAutomatico.DetenerModoAutomatico();
        //Pongo el semáforo en rojo
        modoAutomatico.CambiarARojo();
        //Muestro solo el botón para cambiar a amarillo
        botonRojo.SetActive(false);
        botonAmarillo.SetActive(true);
        botonVerde.SetActive(false);
    }

    //Función del botón amarillo
    public void PulsarAmarillo()
    {
        //Pongo el semáforo en amarillo
        modoAutomatico.CambiarAAmarillo();
        //Muestro solo el botón para cambiar a verde
        botonRojo.SetActive(false);
        botonAmarillo.SetActive(false);
        botonVerde.SetActive(true);
    }

    //Función del botón verde
    public void PulsarVerde()
    {
        //Pongo el semáforo en verde
        modoAutomatico.CambiarAVerde();
        //Muestro solo el botón para cambiar a rojo
        botonRojo.SetActive(true);
        botonAmarillo.SetActive(false);
        botonVerde.SetActive(false);
    }

    //Función del botón rojo
    public void PulsarRojo()
    {
        //Pongo el semáforo en rojo
        modoAutomatico.CambiarARojo();
        //Muestro solo el botón para cambiar a amarillo
        botonRojo.SetActive(false);
        botonAmarillo.SetActive(true);
        botonVerde.SetActive(false);
    }

    //Esconde los tres botones de color (se usa al volver al modo auto)
    public void OcultarBotones()
    {
        botonRojo.SetActive(false);
        botonAmarillo.SetActive(false);
        botonVerde.SetActive(false);
    }
}