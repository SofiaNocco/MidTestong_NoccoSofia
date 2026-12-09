using UnityEngine;
using TMPro; //Per usare il TextMeshProUGUI

public class ScoreManager : MonoBehaviour
{
    //Testi da trascinare nell'Inspector che saranno i container per gli score
    public TextMeshProUGUI leftScoreText;
    public TextMeshProUGUI rightScoreText;

    //Punteggi di partenza
    int leftScore = 0;
    int rightScore = 0;

    //Chiamata solo una volta all'inizio e mette subito i due score a 0
    private void Start()
    {
        UpdateUI();
    }

    //Chiamata da GoalTrigger
    public void AddPoint(bool leftPlayer)
    {
        //Aumenta di uno lo score del player corretto
        if (leftPlayer)
            leftScore++;
        else
            rightScore++;

        UpdateUI();
    }

    //Prende il punteggio e lo trasforma in stringa per metterlo nei due TextMeshProUGUI
    void UpdateUI()
    {
        leftScoreText.text = leftScore.ToString();
        rightScoreText.text = rightScore.ToString();
    }
}
