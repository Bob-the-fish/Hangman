using UnityEngine;

public class EasyClicked : MonoBehaviour
{
    public string[] difficulty;
    public string difficultyEasy = "Easy";
    public string selectedDifficulty;
    public int selectedDifficultyIndex;
    string filePath;
    public void SelectTextFilesEasy()
    {
        //selectedDifficultyIndex = Random.Range(0, difficulty.Length);
        //selectedDifficulty = difficulty[0];
        filePath = $"{Application.dataPath}/WordFiles/{difficultyEasy}.txt";
        // Debug.Log(filePath);
    }
}
