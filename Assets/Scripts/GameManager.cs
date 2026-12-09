using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class GameManager : MonoBehaviour
{
    public Ball ball; //Riferimento alla pallina

    //Scritta "PREMI UN TASTO PER INIZIARE" che lampeggia
    public TextMeshProUGUI startText;
    public float blinkTime = 0.8f;
    float blinkTimer = 0; //Cronometro

    //Pannello del menu di pausa (deve essere disattivato all'inizio)
    public GameObject pauseMenu;

    bool waitingForStart = false;
    bool isPaused = false;

    private void Start()
    {
        pauseMenu.SetActive(false); //Nasconde il menú all'inizio 
        Time.timeScale = 1; //Se in una partita precedente era rimasto a 0 lo rimette a 1
        WaitForStart(); //Aspetta che venga premuto un tasto 
    }

    //La pallina torna al centro e il gioco aspetta che il giocatore prema un tasto
    public void WaitForStart()
    {
        ball.ResetPosition();
        waitingForStart = true;
        blinkTimer = 0;
        startText.enabled = true;
    }

    void StartRound()
    {
        waitingForStart = false; //Esce dall'attesa
        startText.enabled = false; //Nasconde la scritta
        ball.Launch(); //Lancia la pallina
    }

    public void Update()
    {
        //ESC apre/chiude la pausa
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
                Resume();
            else
                Pause();
            return;
        }

        if (isPaused)
            return;

        if (waitingForStart)
        {
            //Scritta lampeggiante
            blinkTimer += Time.deltaTime; //Somma i secondi trascorsi dall'ultimo frame
            if (blinkTimer >= blinkTime) //Controlla se é bastato abbastanza tempo
            {
                startText.enabled = !startText.enabled; //Inverte la visibilitá della scritta
                blinkTimer = 0; //Riparte il conteggio
            }

            //Un tasto qualsiasi fa partire la pallina
            if (Keyboard.current.anyKey.wasPressedThisFrame)
            {
                StartRound();
            }
        }
    }

    public void Pause()
    {
        isPaused = true;
        Time.timeScale = 0;
        pauseMenu.SetActive(true); //Attiva il menú di pausa
    }

    //Collegata al bottone "Riprendi"
    public void Resume()
    {
        isPaused = false;
        Time.timeScale = 1;
        pauseMenu.SetActive(false); //Fa ritornare al gioco e nasconde il menú di pausa
    }

    //Collegata al bottone "Esci"
    public void QuitGame()
    {
        //Ferma la modalitá di Plau nell'editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; 
#else
        Application.Quit(); //Chiude il gioco nella modalitá compilata (Build)s
#endif
    }
}
