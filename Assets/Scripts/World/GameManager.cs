using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

public class GameManager : MonoBehaviour
{
    [Header("Objetivos y Puerta")] //Recordatorio, los Headers me sirven para que en el inspector de Unity me salgan "separados" por "categoria" y no tener todo
                                    // desparramado en el inspector y saber que cosa toca que cosa
    public int botinParaAbrirPuerta = 3;
    public int botinTotal = 4;
    public GameObject puertaSecreta; // Aqui debo arrastrar la puerta del 4to botin

    [Header("Escena del Menú Principal")]
    public string nombreEscenaMenu = "Menu";

    private int botinRecogido = 0;
    private bool juegoTerminado = false;
    private bool juegoPausado = false;

    private GameObject panelVictoria;
    private GameObject panelPausa;

    void Start()
    {
        Time.timeScale = 1f;
        CrearInterfaces();
    }

    void Update()
    {
        // Si toco el ESC se abre el menu de pausa (se puede cambiar por otra tecla si despues es mas comodo)
        bool presionoEsc = (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                           || Input.GetKeyDown(KeyCode.Escape);

        if (presionoEsc && !juegoTerminado)
        {
            if (juegoPausado) ReanudarJuego();
            else PausarJuego();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Botin"))
        {
            botinRecogido++;
            Destroy(other.gameObject);
            Debug.Log("Botín: " + botinRecogido + "/" + botinTotal);

            // Al tomar 3 botines se abre la puerta del 4to
            if (botinRecogido == botinParaAbrirPuerta && puertaSecreta != null)
                puertaSecreta.SetActive(false);
        }
        else if (other.CompareTag("Salida") && botinRecogido >= botinTotal)
        {
            GanarNivel();
        }
    }

    void GanarNivel()
    {
        juegoTerminado = true;
        Debug.Log("Nivel completado");

        if (panelVictoria != null)
        {
            panelVictoria.SetActive(true);
            Time.timeScale = 0f; // Pausa el juego para que no me sigan los guardias
        }
    }

    public void PausarJuego()
    {
        juegoPausado = true;
        if (panelPausa != null) panelPausa.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ReanudarJuego()
    {
        juegoPausado = false;
        if (panelPausa != null) panelPausa.SetActive(false);
        Time.timeScale = 1f;
    }

    // Esta parte fue hecha con IA para crear los canvas y botones por codigo por falta de tiempo 
    void CrearInterfaces()
    {
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject eventSystemObj = new GameObject("EventSystem");
            eventSystemObj.AddComponent<EventSystem>();
            eventSystemObj.AddComponent<InputSystemUIInputModule>();
        }

        GameObject canvasObj = new GameObject("CanvasJuego");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        // Menu de victoria
        panelVictoria = CrearPanelBase(canvasObj.transform, "PanelVictoria", new Color(0f, 0f, 0f, 0.85f));
        CrearTexto(panelVictoria.transform, "¡NIVEL COMPLETADO!", new Vector2(0, 180), 60, Color.yellow);
        CrearBoton(panelVictoria.transform, "Reiniciar", new Vector2(0, 40), new Color(0.2f, 0.55f, 0.35f, 1f), BotonReiniciar);
        CrearBoton(panelVictoria.transform, "Menú Principal", new Vector2(0, -60), new Color(0.25f, 0.25f, 0.3f, 1f), BotonMenu);
        CrearBoton(panelVictoria.transform, "Salir", new Vector2(0, -160), new Color(0.65f, 0.2f, 0.2f, 1f), BotonSalir);
        panelVictoria.SetActive(false);

        // Menu de pausa
        panelPausa = CrearPanelBase(canvasObj.transform, "PanelPausa", new Color(0f, 0f, 0f, 0.75f));
        CrearTexto(panelPausa.transform, "PAUSA", new Vector2(0, 180), 60, Color.white);
        CrearBoton(panelPausa.transform, "Continuar", new Vector2(0, 40), new Color(0.2f, 0.55f, 0.35f, 1f), ReanudarJuego);
        CrearBoton(panelPausa.transform, "Menú Principal", new Vector2(0, -60), new Color(0.25f, 0.25f, 0.3f, 1f), BotonMenu);
        CrearBoton(panelPausa.transform, "Salir", new Vector2(0, -160), new Color(0.65f, 0.2f, 0.2f, 1f), BotonSalir);
        panelPausa.SetActive(false);
    }

    GameObject CrearPanelBase(Transform padre, string nombre, Color colorFondo)
    {
        GameObject panel = new GameObject(nombre);
        panel.transform.SetParent(padre, false);
        panel.AddComponent<Image>().color = colorFondo;

        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return panel;
    }

    void CrearTexto(Transform padre, string contenido, Vector2 posicion, int tamanoFuente, Color colorTexto)
    {
        GameObject textoObj = new GameObject("TextoTitulo");
        textoObj.transform.SetParent(padre, false);

        Text texto = textoObj.AddComponent<Text>();
        texto.text = contenido;
        texto.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        texto.fontSize = tamanoFuente;
        texto.fontStyle = FontStyle.Bold;
        texto.alignment = TextAnchor.MiddleCenter;
        texto.color = colorTexto;

        RectTransform rect = textoObj.GetComponent<RectTransform>();
        rect.anchoredPosition = posicion;
        rect.sizeDelta = new Vector2(1000, 120);
    }

    void CrearBoton(Transform padre, string etiqueta, Vector2 posicion, Color colorBoton, UnityEngine.Events.UnityAction accion)
    {
        GameObject botonObj = new GameObject("Btn_" + etiqueta);
        botonObj.transform.SetParent(padre, false);
        botonObj.AddComponent<Image>().color = colorBoton;
        botonObj.AddComponent<Button>().onClick.AddListener(accion);

        RectTransform rect = botonObj.GetComponent<RectTransform>();
        rect.anchoredPosition = posicion;
        rect.sizeDelta = new Vector2(320, 70);

        GameObject textoObj = new GameObject("Texto");
        textoObj.transform.SetParent(botonObj.transform, false);

        Text texto = textoObj.AddComponent<Text>();
        texto.text = etiqueta;
        texto.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        texto.fontSize = 28;
        texto.fontStyle = FontStyle.Bold;
        texto.alignment = TextAnchor.MiddleCenter;
        texto.color = Color.white;

        RectTransform textoRect = textoObj.GetComponent<RectTransform>();
        textoRect.anchorMin = Vector2.zero;
        textoRect.anchorMax = Vector2.one;
        textoRect.offsetMin = Vector2.zero;
        textoRect.offsetMax = Vector2.zero;
    }

    public void BotonReiniciar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BotonMenu()
    {
        Time.timeScale = 1f;
        if (Application.CanStreamedLevelBeLoaded(nombreEscenaMenu))
            SceneManager.LoadScene(nombreEscenaMenu);
        else
            Debug.LogWarning("Falta agregar la escena Menu en Build Profiles");
    }

    public void BotonSalir()
    {
        // Uso Debug.Log para probarlo en el editor porque Application.Quit solo funciona al compilar
        Debug.Log("Boton Salir presionado");
        Application.Quit();
    }
}
