using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Networking;
using UnityEngine.Android;
using System;

public class PicProfileEditor : MonoBehaviour
{
    public Image profileImage;
    private Texture2D selectedImage;

    // Método para cambiar la foto de perfil
    public void ChangeProfileImage()
    {
        // Asegúrate de tener los permisos necesarios en el archivo AndroidManifest.xml
        if (!Permission.HasUserAuthorizedPermission(Permission.Camera))
        {
            Permission.RequestUserPermission(Permission.Camera);
        }
        else
        {
            // Abre la cámara para tomar una foto
            TakePhoto();
        }
    }

    // Método para tomar una foto
    private void TakePhoto()
    {
        StartCoroutine(TakePhotoCoroutine());
    }

    private IEnumerator TakePhotoCoroutine()
    {
        yield return Application.RequestUserAuthorization(UserAuthorization.WebCam);
        if (Application.HasUserAuthorization(UserAuthorization.WebCam))
        {
            WebCamTexture cameraTexture = new WebCamTexture();
            if (cameraTexture != null)
            {
                // Inicia la cámara
                cameraTexture.Play();
                yield return new WaitForSeconds(0.5f); // Espera a que la cámara se inicie

                // Crea una textura y asigna los datos de la cámara a ella
                Texture2D photo = new Texture2D(cameraTexture.width, cameraTexture.height);
                photo.SetPixels(cameraTexture.GetPixels());
                photo.Apply();

                // Detén la cámara
                cameraTexture.Stop();

                // Asigna la imagen tomada a la variable selectedImage y al componente Image
                selectedImage = photo;
                profileImage.sprite = Sprite.Create(selectedImage, new Rect(0, 0, selectedImage.width, selectedImage.height), Vector2.zero);
            }
        }
    }
}

