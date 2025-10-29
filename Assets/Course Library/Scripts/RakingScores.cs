using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RankingDisplay : MonoBehaviour
{
    public TextMeshProUGUI rankingText;
    public ScoreManager scoreManager;

    public void ShowRanking()
    {
        rankingText.text = "";
        List<PlayerScore> topScores = scoreManager.GetTopScores();

        for (int i = 0; i < topScores.Count; i++)
        {
            rankingText.text += $"{i + 1}. {topScores[i].playerName}: {topScores[i].score}\n";
        }
    }
}

