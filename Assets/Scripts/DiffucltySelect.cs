using UnityEngine;

public class DiffucltySelect : MonoBehaviour
{
    public static bool NotselectedYet;
    public void SelectDif(int i)
    {
        MainGameplayLoop.selectedDifficultyIndex = i;
        Debug.Log($"Difficulty Index is {i}");
        NotselectedYet = true;
        Debug.Log("NotselectedYet = True");
    }
}
