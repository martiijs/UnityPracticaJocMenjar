using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using UnityEngine;

[System.Serializable]
public class PlayerScore
{
    public string playerName;
    public int score;

    public PlayerScore() { } // Necessari per a la serialització XML
    public PlayerScore(string name, int score)
    {
        playerName = name;
        this.score = score;
    }
}

[System.Serializable]
[XmlRoot("ScoreList")]
public class ScoreList
{
    [XmlElement("PlayerScore")]
    public List<PlayerScore> scores = new List<PlayerScore>();
}

public class ScoreManager : MonoBehaviour
{
    private string filePath;
    public ScoreList scoreList = new ScoreList();

    void Awake()
    {
        filePath = Path.Combine(Application.dataPath, "scores.xml");
        LoadScores();
        Debug.Log(filePath);
    }

    public void SaveScore(string name, int score)
    {
        scoreList.scores.Add(new PlayerScore(name, score));
        scoreList.scores.Sort((a, b) => b.score.CompareTo(a.score)); // Ordre descendent

        // Quedar-se només amb els 3 millors
        if (scoreList.scores.Count > 3)
        {
            scoreList.scores = scoreList.scores.GetRange(0, 3);
        }

        SaveScores();
    }


    void SaveScores()
    {
        XmlSerializer serializer = new XmlSerializer(typeof(ScoreList));
        using (FileStream stream = new FileStream(filePath, FileMode.Create))
        {
            serializer.Serialize(stream, scoreList);
        }
    }

    void LoadScores()
    {
        if (File.Exists(filePath))
        {
            XmlSerializer serializer = new XmlSerializer(typeof(ScoreList));
            using (FileStream stream = new FileStream(filePath, FileMode.Open))
            {
                scoreList = (ScoreList)serializer.Deserialize(stream);
            }
        }
    }

    public List<PlayerScore> GetTopScores(int max = 10)
    {
        return scoreList.scores.GetRange(0, Mathf.Min(max, scoreList.scores.Count));
    }
}

