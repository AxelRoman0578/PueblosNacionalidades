using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Home_Manager : MonoBehaviour
{
    public void Go_Image_Reco(){
        SceneManager.LoadScene("ImageReco");
    }

    public void Go_Surface_Reco(){
        SceneManager.LoadScene("SurfaceReco");
    }

    public void Go_Tutorial(){
        SceneManager.LoadScene("SC");
    }

    public void Go_Perfil(){
        SceneManager.LoadScene("User_panel");
    }

    public void Go_Home(){
        SceneManager.LoadScene("Home");
    }

    public void Go_Start(){
        SceneManager.LoadScene("Start");
    }
}
