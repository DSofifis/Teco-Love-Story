using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NavegacionEscenas : MonoBehaviour
{
    //NOTA: Código innecesariamente largo, optimizar para full release

    [Header ("Menu panel")]
    public GameObject menu;
    public GameObject menuFondo;

    [Header ("Nueva Partida")]
    public GameObject nuevaPartida;

    [Header ("Partidas Guardadas")]

    public GameObject partidasGuardadas;
    public GameObject partidasGuardadasFondo;

     [Header ("Galería")]

    public GameObject galeria;
    public GameObject galeriaFondo;

        [Header ("Configuración")]

    public GameObject config;
    public GameObject configFondo;

            [Header ("Salir")]

    public GameObject salir;

    public bool menuActivo=false;
    public bool nuevaPartidaActivo=false;
    public bool partidasActivo=false;
    public bool galeriaActivo=false;
    public bool configActivo=false;
    public bool salirActivo=false;

    private void Start()
    {
        MenuActivar();
    }

    public void MenuActivar()
    {
    menuActivo=true;
    nuevaPartidaActivo=false;
    partidasActivo=false;
    galeriaActivo=false;
    configActivo=false;
    salirActivo=false;
    PanelesBooleanos();
    }

    public void NuevaPartidaActivar()
    {
    menuActivo=true;
    nuevaPartidaActivo=true;
    partidasActivo=false;
    galeriaActivo=false;
    configActivo=false;
    salirActivo=false;
    PanelesBooleanos();
    }

    public void PartidasActivar()
    {
    menuActivo=false;
    nuevaPartidaActivo=false;
    partidasActivo=true;
    galeriaActivo=false;
    configActivo=false;
    salirActivo=false;
    PanelesBooleanos();
    }

    public void GaleriaActivar()
    {
    menuActivo=false;
    nuevaPartidaActivo=false;
    partidasActivo=false;
    galeriaActivo=true;
    configActivo=false;
    salirActivo=false;
    PanelesBooleanos();
    }

    public void ConfigActivar()
    {
    menuActivo=false;
    nuevaPartidaActivo=false;
    partidasActivo=false;
    galeriaActivo=false;
    configActivo=true;
    salirActivo=false;
    PanelesBooleanos();
    }

    public void SalirActivar()
    {
    menuActivo=true;
    nuevaPartidaActivo=false;
    partidasActivo=false;
    galeriaActivo=false;
    configActivo=false;
    salirActivo=true;
    PanelesBooleanos();
    }




    public void PanelesBooleanos()
    {
        //MENU
        if (menuActivo == true)
        {
            menu.SetActive(true);
            menuFondo.SetActive(true);
        }
        else
        {
            menu.SetActive(false);
            menuFondo.SetActive(false);
        }
        
        //NUEVA PARTIDA
        if (nuevaPartidaActivo == true)
        {
            nuevaPartida.SetActive(true);
        }
        else
        {
            nuevaPartida.SetActive(false);
        }

        //PARTIDAS
        if (partidasActivo == true)
        {
            partidasGuardadas.SetActive(true);
            partidasGuardadasFondo.SetActive(true);
        }
        else
        {
            partidasGuardadas.SetActive(false);
            partidasGuardadasFondo.SetActive(false);
        }

        //GALERÍA
        if (galeriaActivo == true)
        {
            galeria.SetActive(true);
            galeriaFondo.SetActive(true);
        }
        else
        {
            galeria.SetActive(false);
            galeriaFondo.SetActive(false);
        }

        //CONFIGURACIÓN
        if (configActivo == true)
        {
            config.SetActive(true);
            configFondo.SetActive(true);
        }
        else
        {
            config.SetActive(false);
            configFondo.SetActive(false);
        }

        //SALIR
        if (salirActivo == true)
        {
            salir.SetActive(true);
        }
        else
        {
            salir.SetActive(false);
        }
    }

}
