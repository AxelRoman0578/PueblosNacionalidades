# Menú, foto y selfie

Rama: `codex/menu-foto-selfie`.

En `ImageReco` y `SurfaceReco`, el menú de navegación derecho se reemplaza por
una flecha **Regresar** que vuelve a `Home`. Se retiran de esas escenas las
opciones Menú principal, Perfil y Cerrar sesión. Los controles de vestimenta,
audio y selección de personajes siguen disponibles.

## Uso

1. Enfoca un marcador del libro o selecciona un personaje en superficies.
2. Pulsa **Foto** para guardar la vista de la cámara con el personaje, sin los
   controles ni los textos de la interfaz. Se muestra la imagen guardada.
3. Pulsa **Selfie** para usar la cámara frontal con el último personaje
   seleccionado. Arrastra al personaje para acomodarlo; usa dos dedos para
   cambiar su tamaño. Se conserva la pose y la vestimenta de ese momento.
4. Pulsa **Foto** para guardar la selfie y **Continuar** para cerrar la vista
   previa. **Cámara AR** o la flecha de regreso restauran el reconocimiento.

Sin un personaje seleccionado se muestra una indicación antes de abrir la
cámara frontal. Si no existe cámara frontal, se mantiene la vista AR. Si la
apertura falla, se restaura la escena de reconocimiento.

## Fotos y cámaras

- Android 10 o posterior: galería, carpeta `Pictures/Pueblos y Nacionalidades`.
  Se utiliza MediaStore, sin solicitar acceso general al almacenamiento.
- Editor: carpeta local `Capturas`, excluida de Git. Con una sola webcam, el
  Editor la reutiliza para comprobar el flujo; en Android se exige una frontal.
- La selfie conserva una copia visual del personaje y libera Vuforia antes de
  abrir la cámara frontal. Al volver se recarga la escena AR para reconstruir
  sus observadores. Esto reinicia la selección de superficies.
- En el Editor de Windows se precarga `UnityDriver.dll` desde el paquete
  instalado de Vuforia 10, para evitar un fallo de resolución de la DLL al
  iniciar Play en Unity 6. Este ajuste no se incluye en la aplicación Android.
- El indicador de suelo vuelve a referenciar el componente del paquete actual
  de Vuforia, eliminando una referencia al SDK antiguo.

## Validación

En Unity: **Tools → Pueblos y Nacionalidades** permite verificar las dos
escenas, compilar los scripts Android y ejecutar las pruebas de foto/selfie.
Los resultados se escriben en `Logs/PhotoScenes-Check.txt`,
`Logs/Migration-AndroidScripts.txt` y `Logs/PhotoPlayMode-<escena>.txt`.

La prueba en Editor usa un personaje existente como muestra y una webcam.
No sustituye la comprobación en un teléfono de la cámara frontal, orientación,
gesto de dos dedos, galería y reconocimiento de las imágenes físicas del libro.
