using System;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class SavingAndLoading : MonoBehaviour
{
    string filePath;
    string filePathForScore;
    //string.find currentWord;
    //by mkaing this public, I can access it from the inspector
    // its making a MainGameplayLoop to attatch the MainGameplayLoop script to
    // then calling it mainGameLoop
    public MainGameplayLoop mainGameLoop;
    // creating a variable to update later with the corresponding variable 
    [Header("Saved Data")]
    public string currentWord;// = .currentWord
    public int currentScoreInt;
    private string currentScoreString;
    public int currentLivesInt;
    private string currentLivesString;
    public int currentDifficultyIndexInt;
    private string currentDifficultyIndexString;
    public string currentCorrectLettersString;
    private List<char> currentCorrectLettersList;
    public int currentCorrectAmountInt;
    private string currentCorrectCountString;
    public string currentRemainLettersString;
    private List<string> currentRemainLettersList;


    string[] savesInFile;


    void Start()
    {
        // this pulls the script into the mainGameLoop variable from earlier
        mainGameLoop = GetComponent<MainGameplayLoop>();
        // This tells the text file were to go in the project bar, so I can open it
        filePath = Application.dataPath + "/SavedWord.txt";
        filePathForScore = Application.dataPath + "/SavedScore.txt";
        // This calls for the word to be saved. This will need to be called every time the player hits save
        //SaveWord();

    }

    // Update is called once per frame
    public void SaveWord() 
    {
        // mainGameLoop is now the script, so doing mainGameLoop.currentWord is pulling the variable "currentWord"
        // from the attatched script
        currentWord = mainGameLoop.currentWord;
        currentScoreInt = mainGameLoop.scoreToSave;
        currentLivesInt = mainGameLoop.lives;
        currentDifficultyIndexInt = MainGameplayLoop.selectedDifficultyIndex;
        currentCorrectLettersList = new List<char>(mainGameLoop.correctLetters);
        currentCorrectAmountInt = mainGameLoop._correctCount;
        currentRemainLettersList = new List<string>(mainGameLoop.letters);

        //currentCorrectLettersString = currentCorrectLettersList.ToString();
        currentCorrectLettersString = String.Join("",currentCorrectLettersList);
        currentRemainLettersString = String.Join(",",currentRemainLettersList);

            //currentScoreString = ToString(currentScoreInt);
            // this then writes that variable onto the save text file
            WriteTextFile($"{currentWord}|{currentScoreInt}|{currentLivesInt}|{currentDifficultyIndexInt}|{currentCorrectAmountInt}|{currentCorrectLettersString}|{currentRemainLettersString}");
        //WriteTextFileForScore(currentScoreString);
        // this reads it out to me, to make sure it's corrects
        Debug.Log($"Saved word was: {ReadTextFile()}");
    }

    public void LoadWord()
    {
        SplitSaveFile(ReadTextFile());
        //currentWord = (ReadTextFile());

        currentWord = savesInFile[0];
        currentScoreString = savesInFile[1];
        currentLivesString = savesInFile[2];
        currentDifficultyIndexString = savesInFile[3];
        currentCorrectCountString = savesInFile[4];
        currentCorrectLettersList = new List<char>(savesInFile[5]);
        currentRemainLettersString = savesInFile[6];

        /*
        for (int i = 5; i < savesInFile.Length; i++)
        {
            currentCorrectLettersList = new List<char>(savesInFile[i]);
        }
        */

        currentScoreInt = int.Parse(currentScoreString);
        currentLivesInt= int.Parse(currentLivesString);
        currentDifficultyIndexInt= int.Parse( currentDifficultyIndexString);
        currentCorrectAmountInt = int.Parse(currentCorrectCountString);
        currentRemainLettersList = new List<string>(currentRemainLettersString.Split(","));

            mainGameLoop.currentWord = currentWord;
        mainGameLoop.scoreToSave = currentScoreInt;
        mainGameLoop.lives = currentLivesInt;
        MainGameplayLoop.selectedDifficultyIndex = currentDifficultyIndexInt;
        mainGameLoop.correctLetters = currentCorrectLettersList;
        mainGameLoop._correctCount = currentCorrectAmountInt;
        mainGameLoop.letters = currentRemainLettersList;
    }

    void WriteTextFile(string content)
    {
        File.WriteAllText(filePath, content);
    }
    void WriteTextFileForScore(string content)
    {
        File.WriteAllText(filePathForScore, content);
    }
    string ReadTextFile()
    { 
        return File.ReadAllText(filePath);
    }

    void SplitSaveFile(string saves)
    {
        savesInFile = saves.Split('|');
       
    }
}
