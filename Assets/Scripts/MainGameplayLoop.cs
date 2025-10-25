using UnityEngine;
using System.IO;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainGameplayLoop : MonoBehaviour
{
    // public TextAsset;

    public string[] difficulty;
    public static string selectedDifficulty;
    public static int selectedDifficultyIndex;
    public int lives = 8;
    public static int score = 0;
    public int scoreToSave = 0;
    public char newLetter;
    public List<string> letters = new List<string>() { "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m", "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z" };
    public List<char> correctLetters;
    public List<Text> prefabSpawnedText;
    string letter;
    public int _correctCount;

    string filePath;

    public string currentWord;
    [SerializeField] char _guessedLetter;
    [SerializeField] int _amountInWord;
    [SerializeField] Text _scoreDisplay;
    [SerializeField] Text _livesDisplay;
    [SerializeField] Text _scoreFinal;
    [SerializeField] Text _wordDisplay;
    [SerializeField] Text _guessedLetters;
    

    //Display
    public char[] characters;
    public GameObject characterDisplayPrefab;
    public Transform spawnLocation;
    public Text[] textDisplay;


    public GameObject _gameOverScreen;
    public GameObject _difficultyScreen;
    public GameObject _mainMenuScreen;

    void OnEnable()
    {
        //this._difficultyScreen.SetActive(false);
        //this._mainMenuScreen.SetActive(true);
        Debug.Log("Reaached start");
        //this._gameOverScreen.SetActive(true);
       // score = 0;
        Debug.Log("Score Reset");
        NewWord();
       
        //this._gameOverScreen.SetActive(false);

        //prefabSpawnedText.Clear();
        //SelectTextFiles();
        //_currentWord = SplitTextFile(ReadTextFile());
        //characters = _currentWord.ToCharArray();
        ////Debug.Log(characters.Length);
        //textDisplay = new Text[characters.Length];
        //for (int i = 0; i < characters.Length; i++)
        //{
        //    Text currentLetter = Instantiate(characterDisplayPrefab, spawnLocation).GetComponentInChildren<Text>();
        //    textDisplay[i] = currentLetter;
        //    prefabSpawnedText.Add(currentLetter);

        //}


        //if (_currentWord.Contains(_guessedLetter))
        //{
        //    _amountOfWord = 0;
        //    for (int i = 0; i < _currentWord.Length; i++)
        //    {
        //        if (_guessedLetter == _currentWord[i])
        //        {
        //            _amountOfWord ++;
        //        }    
        //    }
        //    Debug.Log($"The word contains {_amountOfWord} {_guessedLetter}");
        //}
        //else
        //{
        //    Debug.Log($"{_guessedLetter} is not in the word");
        //}
        //Debug.Log($"The word is {_currentWord.Length} letters long") 
    }

    // This is called when I need a new word
    public void NewWord()
    {
        Debug.Log("NewWord recieved");
        Debug.Log(score);
        // This converts the score (which is a integer) into a string, and then applies that to the UI
        _scoreDisplay.text = score.ToString();
        // deactivates the game over screen (just in case it was active)
        this._gameOverScreen.SetActive(false);
        // This clears the list, so it can be refilled with the new word

        ClearDisplayWord();
        // calls the code that chooses the correct difficulty file 
        SelectTextFiles();
        // This cals the code split the words on the difficulty file, and turns it into a variable
        currentWord = SplitTextFile(ReadTextFile());
        Debug.Log($"NewWord = {currentWord}");
        // This calls the code for displaying the word
        SetDisplayWord();

        // a stupidly long list of every single letter
        letters = new List<string>() { "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m", "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z" };
        // resets lives
        lives = 8;
        scoreToSave = score; // Updating the score for saving
        
    }
    // When this is called, the lines at the bottom get cleared
    public void ClearDisplayWord()
    {
        // basically, goes through to each line individually, and deletes it. 
        foreach (var item in prefabSpawnedText)
        {
            Destroy(item.GetComponentInParent<ThisObjectHere>().gameObject);
        }
        prefabSpawnedText.Clear();
    }
    // When this is called, it places the current number of lines at the bottom 
    public void SetDisplayWord()
    {
        // turns the word into an array of characters 
        characters = currentWord.ToCharArray();
        //Debug.Log(characters.Length);
        // creates a new Text, with the length of the current word
        textDisplay = new Text[characters.Length];

        for (int i = 0; i < characters.Length; i++)
        {
            // creates a new text, sets it as the prefab "_" and spawns it in th correct location
            Text currentLetter = Instantiate(characterDisplayPrefab, spawnLocation).GetComponentInChildren<Text>();
            // sets that letter in [i] in the display
            textDisplay[i] = currentLetter;
            // adds the letter to the prefab
            prefabSpawnedText.Add(currentLetter);

        }
    }
    // When called, it calls te correct difficulty file
    void SelectTextFiles()
    {
        //selectedDifficultyIndex = Random.Range(0, difficulty.Length);
        
        // selectedDifficultyIndex is chosen when difficulty is slected.
        // It then sorts through the difficulty array to find what word is set in that location.
        // selectedDifficulty is then assigned this word as a string
        selectedDifficulty = difficulty[selectedDifficultyIndex];
        // the word given to selectedDificulty is the name of a difficulty file, which is then found here
        filePath = $"{Application.dataPath}/WordFiles/{selectedDifficulty}.txt";
        // Debug.Log(filePath);
    }

    // When called, it reads the selected difficulty text file, and returns a string
    string ReadTextFile()
    {
        return File.ReadAllText(filePath);
    }

    // When called, it splits up the text file into an array, and then chooses a random word. This is the chosen word
    string SplitTextFile(string words)
    {
        // this seperates the words in the file each time it sees "|" and puts them in an array
        string[] wordsInFile = words.Split('|');
        // then it chooses a random word from the new array
        string _currentWord = wordsInFile[Random.Range(0, wordsInFile.Length)];
        // and returns that word
        return _currentWord;
    }
    //string NewWordSelect(string words)
    //{

    //}

    // This is all the input stuff
    void OnGUI()
    {
        // only if your alive
        if (lives > 0)
        {
            //we are storing a Unity Processed Event which we are going to call current event, because it will store the current event being processed right now
            Event currentEvent = Event.current;
            //if this event that is happening right now is a key on a keyboard
            if (currentEvent.isKey)
            {
                //speciffically when the key is pressed down
                if (Input.GetKeyDown(currentEvent.keyCode))
                {
                    //if the name of the key is a single character
                    if (currentEvent.keyCode.ToString().Length == 1)
                    {
                        //and that character is a letter
                        if (char.IsLetter(currentEvent.keyCode.ToString()[0]))
                        {
                            //and we havent guessed that letter
                            if (letters.Contains(currentEvent.keyCode.ToString().ToLower()))
                            {
                                //print the letter
                                Debug.Log(currentEvent.keyCode.ToString());
                                //checking each character
                                for (int i = 0; i < characters.Length; i++)
                                {
                                    // to see if the input letter is in the word
                                    if (characters[i].ToString() == currentEvent.keyCode.ToString().ToLower())
                                    {
                                        // then change the display to show the letter
                                        textDisplay[i].text = characters[i].ToString();
                                    }
                                }
                                // remove the letter thats pressed from letters to guess from
                                letters.Remove(currentEvent.keyCode.ToString().ToLower());
                                //update the new letter being guessed for the update function (in this case late update as its waiting for this event)
                                newLetter = char.Parse(currentEvent.keyCode.ToString().ToLower());
                            }
                        }
                    }
                }
            }
        }
    }

    void LateUpdate()
    {
        // if the difficulty has not been selected yet (pulling variable from other script)
        if (DiffucltySelect.NotselectedYet)
        {
            //call new word
            NewWord();
            Debug.Log("NewWord called");
            DiffucltySelect.NotselectedYet = false;
            Debug.Log("NotselectedYet = False");
        }
        // check if your alive
        if (lives > 0)
        {
            #region My First attempt
            //if (letters.Contains("a"))
            //{
            //    if (Input.GetKeyUp(KeyCode.A))
            //    {
            //        newLetter = 'a';
            //        letters.Remove("a");
            //    }
            //}
            //if (letters.Contains("b"))
            //{
            //    if (Input.GetKeyUp(KeyCode.B))
            //    {
            //        newLetter = 'b';
            //        letters.Remove("b");
            //    }
            //}
            //if (letters.Contains("c"))
            //{
            //    if (Input.GetKeyUp(KeyCode.C))
            //    {
            //        newLetter = 'c';
            //        letters.Remove("c");
            //    }
            //}
            //if (letters.Contains("d"))
            //{
            //    if (Input.GetKeyUp(KeyCode.D))
            //    {
            //        newLetter = 'd';
            //        letters.Remove("d");
            //    }
            //}
            //if (letters.Contains("e"))
            //{
            //    if (Input.GetKeyUp(KeyCode.E))
            //    {
            //        newLetter = 'e';
            //        letters.Remove("e");
            //    }
            //}
            //if (letters.Contains("f"))
            //{
            //    if (Input.GetKeyUp(KeyCode.F))
            //    {
            //        newLetter = 'f';
            //        letters.Remove("f");
            //    }
            //}
            //if (letters.Contains("g"))
            //{
            //    if (Input.GetKeyUp(KeyCode.G))
            //    {
            //        newLetter = 'g';
            //        letters.Remove("g");
            //    }
            //}
            //if (letters.Contains("h"))
            //{
            //    if (Input.GetKeyUp(KeyCode.H))
            //    {
            //        newLetter = 'h';
            //        letters.Remove("h");
            //    }
            //}
            //if (letters.Contains("i"))
            //{
            //    if (Input.GetKeyUp(KeyCode.I))
            //    {
            //        newLetter = 'i';
            //        letters.Remove("i");
            //    }
            //}
            //if (letters.Contains("j"))
            //{
            //    if (Input.GetKeyUp(KeyCode.J))
            //    {
            //        newLetter = 'j';
            //        letters.Remove("j");
            //    }
            //}
            //if (letters.Contains("k"))
            //{
            //    if (Input.GetKeyUp(KeyCode.K))
            //    {
            //        newLetter = 'k';
            //        letters.Remove("k");
            //    }
            //}
            //if (letters.Contains("l"))
            //{
            //    if (Input.GetKeyUp(KeyCode.L))
            //    {
            //        newLetter = 'l';
            //        letters.Remove("l");
            //    }
            //}
            //if (letters.Contains("m"))
            //{
            //    if (Input.GetKeyUp(KeyCode.M))
            //    {
            //        newLetter = 'm';
            //        letters.Remove("m");
            //    }
            //}
            //if (letters.Contains("n"))
            //{
            //    if (Input.GetKeyUp(KeyCode.N))
            //    {
            //        newLetter = 'n';
            //        letters.Remove("n");
            //    }
            //}
            //if (letters.Contains("o"))
            //{
            //    if (Input.GetKeyUp(KeyCode.O))
            //    {
            //        newLetter = 'o';
            //        letters.Remove("o");
            //    }
            //}
            //if (letters.Contains("p"))
            //{
            //    if (Input.GetKeyUp(KeyCode.P))
            //    {
            //        newLetter = 'p';
            //        letters.Remove("p");
            //    }
            //}
            #endregion
            //check if the letter is a new letter
            if (newLetter != _guessedLetter)
            {
                _guessedLetters.text = "";
                foreach (string letter in letters)
                {
                    _guessedLetters.text += (letter + " ");
                }
                // make them the same
                _guessedLetter = newLetter;
                // check it actualy contains the letter
                if (currentWord.Contains(_guessedLetter))
                {
                    //reset the variable
                    _amountInWord = 0;
                    // checking each letter
                    for (int i = 0; i < currentWord.Length; i++)
                    {
                        // everytime the letter is in the word
                        if (_guessedLetter == currentWord[i])
                        {
                            // how many times it's in the word
                            _amountInWord++;
                        }
                    }
                    correctLetters.Add(newLetter);
                    Debug.Log($"The word contains {_amountInWord} {_guessedLetter}");
                    _correctCount = _correctCount + _amountInWord;
                    if (_correctCount == currentWord.Length) // Guessed word correctly
                    {
                        Debug.Log("You guessed the word!");
                        Debug.Log($"The word was {currentWord}!");
                        score = score + lives; // increasing score
                        _scoreDisplay.text = score.ToString(); // Updating score display
                        lives = 8; // reseting lives
                        // score++;
                        Invoke("Reload", 1); // reloads the page

                    }
                }
                // doesn't contain the letter
                else
                {
                    Debug.Log($"{_guessedLetter} is not in the word");
                    // lose a life
                    lives--;
                    // Update lives display
                    _livesDisplay.text = lives.ToString();
                    Debug.Log($"Lives = {lives}");
                    // if your dead
                    if (lives == 0)
                    {
                        _scoreFinal.text = $"Score:{score.ToString()}";
                        this._gameOverScreen.SetActive(true);
                        Debug.Log("Game Over");
                        Debug.Log($"The word was {currentWord}");
                        _wordDisplay.text =($"The word was {currentWord}");
                        score = 0;
                    }
                }
                Debug.Log($"The word is {currentWord.Length} letters long");
            }
            if (_scoreDisplay.text != score.ToString())
            {
                _scoreDisplay.text = score.ToString();
            }
        }
    }
    // This is the reload functoin. When called, it resests the whole game, but keeps the score.
    public void Reload()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Debug.Log(score);
        _scoreDisplay.text = score.ToString();
       // NewWord();
        DiffucltySelect.NotselectedYet = true;
        Debug.Log("NewWord called");
        Debug.Log($"Difficulty = {selectedDifficultyIndex}");
    }

    // called when load button pressed
    // it makes sure all loaded files are put back into the scene
    public void LoadFiles()
    {
        score = scoreToSave;
        _livesDisplay.text = lives.ToString();
        _guessedLetters.text = "";
        foreach (string letter in letters)
        {
            _guessedLetters.text += (letter + " ");
        }
    }
    public void LoadCorrectLetters()
    {
        //make the guessed letter their value
        if (correctLetters.Count > 0)
        {
            foreach (char letter in correctLetters)
            {
                for (int i = 0; i < characters.Length; i++)
                {
                    // to see if the input letter is in the word
                    if (characters[i].ToString() == letter.ToString())
                    {
                        // then change the display to show the letter
                        textDisplay[i].text = characters[i].ToString();
                    }
                }
            }

        }
        //set the letter list to the saved list
    }
}

// Pubic TextAsset
// characters = chosenword.ToCharArray
// Seperate words by |
