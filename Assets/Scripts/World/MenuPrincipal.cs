using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

public class MenuPrincipal : MonoBehaviour
{
    [Header("Configuración del Menú")]
    public string tituloJuego = "CATCH ME IF YOU CAN";
    public string nombreEscenaJuego = "SampleScene";
    public Sprite imagenDeFondo; // Aqui debo añadir la imagen de fondo 

    void Start()
    {
        Time.timeScale = 1f;
        ConstruirMenu();
    }

    // Esta parte fue hecha con IA para no armar el canvas a mano por tiempo acotado
    void ConstruirMenu()
    {
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject eventSystemObj = new GameObject("EventSystem");
            eventSystemObj.AddComponent<EventSystem>();
            eventSystemObj.AddComponent<InputSystemUIInputModule>();
        }

        GameObject canvasObj = new GameObject("CanvasMenu");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        GameObject fondoObj = new GameObject("FondoMenu");
        fondoObj.transform.SetParent(canvasObj.transform, false);
        Image fondoImg = fondoObj.AddComponent<Image>();

        // Si le pongo imagen la usa si no deja el fondo oscuro por defecto (no encuentro donde cambiarle el color revisar mas tarde)
        if (imagenDeFondo != null)
        {
            fondoImg.sprite = imagenDeFondo;
            fondoImg.color = Color.white;
        }
        else
        {
            fondoImg.color = new Color(0.08f, 0.09f, 0.12f, 1f);
        }

        RectTransform fondoRect = fondoObj.GetComponent<RectTransform>();
        fondoRect.anchorMin = Vector2.zero;
        fondoRect.anchorMax = Vector2.one;
        fondoRect.offsetMin = Vector2.zero;
        fondoRect.offsetMax = Vector2.zero;

        CrearTexto(fondoObj.transform, tituloJuego, new Vector2(0, 180), 68, Color.yellow);
        CrearBoton(fondoObj.transform, "INICIAR", new Vector2(0, -10), new Color(0.18f, 0.55f, 0.34f, 1f), BotonIniciar);
        CrearBoton(fondoObj.transform, "SALIR", new Vector2(0, -120), new Color(0.65f, 0.2f, 0.2f, 1f), BotonSalir);
    }

    void CrearTexto(Transform padre, string contenido, Vector2 posicion, int tamanoFuente, Color colorTexto)
    {
        GameObject textoObj = new GameObject("TituloJuego");
        textoObj.transform.SetParent(padre, false);

        Text texto = textoObj.AddComponent<Text>();
        texto.text = contenido;
        texto.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        texto.fontSize = tamanoFuente;
        texto.fontStyle = FontStyle.Bold;
        texto.alignment = TextAnchor.MiddleCenter;
        texto.color = colorTexto;

        // Sombra para que se lea bien encima de la imagen
        Shadow sombra = textoObj.AddComponent<Shadow>();
        sombra.effectColor = new Color(0, 0, 0, 0.85f);
        sombra.effectDistance = new Vector2(4, -4);

        RectTransform rect = textoObj.GetComponent<RectTransform>();
        rect.anchoredPosition = posicion;
        rect.sizeDelta = new Vector2(1200, 150);
    }

    void CrearBoton(Transform padre, string etiqueta, Vector2 posicion, Color colorBoton, UnityEngine.Events.UnityAction accion)
    {
        GameObject botonObj = new GameObject("Btn_" + etiqueta);
        botonObj.transform.SetParent(padre, false);
        botonObj.AddComponent<Image>().color = colorBoton;
        botonObj.AddComponent<Button>().onClick.AddListener(accion);

        RectTransform rect = botonObj.GetComponent<RectTransform>();
        rect.anchoredPosition = posicion;
        rect.sizeDelta = new Vector2(320, 75);

        GameObject textoObj = new GameObject("Texto");
        textoObj.transform.SetParent(botonObj.transform, false);

        Text texto = textoObj.AddComponent<Text>();
        texto.text = etiqueta;
        texto.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        texto.fontSize = 32;
        texto.fontStyle = FontStyle.Bold;
        texto.alignment = TextAnchor.MiddleCenter;
        texto.color = Color.white;

        RectTransform textoRect = textoObj.GetComponent<RectTransform>();
        textoRect.anchorMin = Vector2.zero;
        textoRect.anchorMax = Vector2.one;
        textoRect.offsetMin = Vector2.zero;
        textoRect.offsetMax = Vector2.zero;
    }

    public void BotonIniciar()
    {
        if (Application.CanStreamedLevelBeLoaded(nombreEscenaJuego))
            SceneManager.LoadScene(nombreEscenaJuego);
        else
            Debug.LogError("Falta agregar la escena en Build Profiles");
    }

    public void BotonSalir()
    {
        // Solo se cierra cuando ya esta buildeado, aqui solo muestra el mensaje
        Debug.Log("Cerrando juego");
        Application.Quit();
    }
}
