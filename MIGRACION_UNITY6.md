# Migración a Unity 6

Editor utilizado: **6000.3.27f1**. Se conservó la versión de Unity del proyecto.

## Cambios aplicados

- Se repararon las referencias de `ImageTargetBehaviour` en 33 prefabs y en `ImageReco`: apuntaban a la DLL exclusiva de iOS. Ahora usan la DLL de ejecución compartida, como el marcador AFRO que sí se cargaba correctamente.
- `MyDefaultTrackableEventHandler` ahora es un `MonoBehaviour` que consulta el `ImageTargetBehaviour` existente. Ya no crea un segundo observador ni lanza `NotImplementedException`. Se preservaron su GUID, campos y métodos usados por los eventos de las escenas.
- Android usa OpenGL ES 3; Windows usa Direct3D 11. Se retiró Vulkan de la lista de Android.
- Android queda preparado para el mínimo de Vuforia 11.4: **Android 10/API 29**, ARM64 e IL2CPP. El SDK objetivo se selecciona automáticamente entre los instalados.
- Firebase App, Analytics, App Check, Auth y Firestore se unificaron en **14.1.0**, con paquetes descargados de Google. Se retiraron las instalaciones antiguas y la copia duplicada del resolvedor de dependencias; se conserva el resolvedor 2.1.1 de Unity Package Manager.
- Se regeneraron las dependencias Gradle y el repositorio local de Android.
- Las escenas habilitadas quedan en este orden: `SC`, `Start`, `main`, `Home`, `ImageReco`, `SurfaceReco`, `User_panel`. Los primeros cuatro índices coinciden con `Constantes.LoginScenes`.
- Se corrigieron el acceso a `User_panel`, el orden de preparación del login y el evento del botón de saludo de SurfaceReco.
- Se evita procesar el mismo toque como ratón y pantalla táctil; los toques sobre UI no seleccionan el mapa. Los colores del título usan el índice de región.
- El gestor de objetos del mapa vuelve a crearse con la escena para no conservar referencias destruidas. El audio persistente evita cargas duplicadas y comprueba clips faltantes.
- Los perfiles se leen y escriben por UID, se comprueban los errores de lectura y guardado, y el registro solo se marca exitoso después de terminar la escritura.
- Los callbacks de Firebase que actualizan Unity se despachan al hilo principal. El acceso nativo con Google muestra una indicación en el editor y se compila para el dispositivo.
- Se corrigieron las validaciones del registro y la desuscripción de eventos. Se retiraron las contraseñas de los logs, PlayerPrefs y del modelo de datos del antiguo formulario REST.
- Se actualizaron las búsquedas de objetos de los scripts propios a las API de Unity 6. `MenuManage.cs` se renombró a `ToggleSubmenus.cs`, conservando su GUID.

## Comprobaciones realizadas

1. Compilación de los scripts del editor usando Unity 6000.3.27f1.
2. Revisión de siete escenas: **cero errores** de scripts faltantes, observadores duplicados o nombres inexistentes de métodos de eventos. El informe está en `Logs/Migration-Validation.txt`.
3. Resolución de las dependencias Android con Firebase 14.1.0: `Logs/Migration-Resolve.log`.
4. Compilación de scripts para el reproductor Android: **41 ensamblados**, sin errores. Informe: `Logs/Migration-AndroidScripts.txt`; log: `Logs/Migration-AndroidScripts.log`.

Las comprobaciones no ejecutaron el login ni crearon, modificaron o eliminaron usuarios en Firebase. No se generó un APK ni se comprobó la cámara en un dispositivo físico.

### Corrección del estado del editor y prueba real de cámara

La revisión inicial dejó `Library/LastSceneManagerSetup.txt` sin escenas guardadas. Al abrir Unity se mostraba `Untitled`, con una cámara normal y una luz, en vez de la escena de la aplicación. La validación ahora conserva la configuración de escenas que estaba abierta y no cierra una escena que ya estaba cargada. En una sesión de validación por lotes sin escenas previas deja preparada la escena inicial `SC`.

Se abrió `ImageReco` en el editor gráfico y se probó en Play durante **40 segundos**. La cámara seguía activa al finalizar y se observaron **1.165 actualizaciones con imágenes nuevas**, con una cámara de escena activa. Resultado: **PASS**, registrado en `Logs/Camera-PlayMode-Check.txt`. También se comprobó por la interfaz el recorrido `ImageReco → Home → ImageReco`, y el video volvió a mostrarse al regresar al reconocimiento. No se registraron excepciones en esa prueba. Esto comprueba el video de cámara en el editor; la detección de un marcador físico y el APK requieren sus pruebas correspondientes.

Unity quedó abierto en `ImageReco`, en Play. Se añadieron accesos `Abrir inicio de la aplicación`, `Abrir reconocimiento de imágenes` y `Comprobar cámara en Play (40 segundos)` bajo `Tools > Pueblos y Nacionalidades`.

Las comprobaciones se pueden repetir desde `Tools > Pueblos y Nacionalidades` en Unity.

## Pendiente: SDK de Vuforia

El proyecto conserva **Vuforia 10.25.4** porque todavía no se dispone del paquete oficial nuevo. Esa versión es anterior al soporte oficial de Unity 6. No se cambió el manifiesto para apuntar a un archivo inexistente.

Para terminar la actualización se necesita `add-vuforia-package-11-4-4.unitypackage` o `com.ptc.vuforia.engine-11.4.4.tgz`, descargado del [portal oficial](https://developer.vuforia.com/downloads/sdk), que solicita iniciar sesión. Cuando esté disponible, se debe instalar el paquete, repetir la validación y probar el APK en un teléfono compatible. Se conservó la licencia existente; su validez con el SDK actualizado debe comprobarse en ejecución.

Vuforia 11.4.4 exige Unity 6 y añade soporte de páginas de memoria Android de 16 KB. La compilación de scripts por sí sola no comprueba la compatibilidad de las bibliotecas nativas ni el reconocimiento de imágenes.

## Copias de respaldo

`MigrationBackup/unity6/` contiene los scripts y configuraciones originales, los prefabs reparados y las instalaciones anteriores de los SDK. Está fuera de Assets para evitar que Unity importe esas DLL antiguas.

`Assets/firebase_unity_sdk` conserva la descarga original 14.0.0; no se debe reimportar sobre la instalación 14.1.0. Los cuatro paquetes utilizados para la instalación final están en `Tools/SDK/Firebase14.1/`.

## Referencias

- [Versiones compatibles con Vuforia](https://developer.vuforia.com/library/vuforia-engine/platform-support/supported-versions/)
- [Notas de Vuforia Engine](https://developer.vuforia.com/library/vuforia-engine/release-notes/vuforia-engine-release-notes/)
- [Paquetes oficiales de Google para Unity](https://developers.google.com/unity/packages)
- [Notas del SDK de Firebase para Unity](https://firebase.google.com/support/release-notes/unity)
