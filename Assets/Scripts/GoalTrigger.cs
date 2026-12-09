using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    //true  = questo trigger e' dietro la paletta DESTRA -> il punto va al giocatore di SINISTRA
    //false = questo trigger e' dietro la paletta SINISTRA -> il punto va al giocatore di DESTRA
    public bool leftPlayerScores = false;

    //Quando il RigidBody della pallina fa colliding con il trigger fa partire questa funzione
    private void OnTriggerEnter2D(Collider2D other)
    {
        //Cerca lo script Ball e restituisce null se non lo trova
        Ball ball = other.GetComponent<Ball>();
        if (ball == null)
            return;

        //Aggiunge il punto al giocatore giusto (parte come rightPlayerScores e poi sul trigger di destra si attiva la spunta di leftPlayerScores per dare il punto al giocatore di sinistra
        ScoreManager scoreManager = FindFirstObjectByType<ScoreManager>();
        scoreManager.AddPoint(leftPlayerScores);

        //La pallina torna al centro e aspetta che il giocatore prema un tasto
        GameManager gameManager = FindFirstObjectByType<GameManager>();
        gameManager.WaitForStart();
    }
}
