using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject[] screens;//0-main, 1-dificuty, 2- game, 3 - game over
    public GameState currentGameState;
    static int index = 0;

    private void Start()
    {
        ChangeScreen(index);
    }
    public void ChangeScreen(int newIndex)
    {
        index = newIndex;
        currentGameState = (GameState)index;

        for (int i = 0; i < screens.Length; i++)
        {
            if (i != index)
            {
                screens[i].SetActive(false);
            }
            else
            {
                screens[i].SetActive(true);
            }
        }
    }


}
public enum GameState
{
    MainMenu,
    Difficulty,
    Playing,
    GameOver
}




/*
 
//difficulty
//score
//lives
//letters
 */