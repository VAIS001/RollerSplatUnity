using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager singleton;
	public int lvlCount = 0;
	public int MAX_LEVELCOUNT = 4;
	public Text levelText;

    private GroundPiece[] allGroundPieces;

    private void Start()
    {
		
        SetupNewLevel();
    }

    private void SetupNewLevel()
    {
		levelText = Object.FindAnyObjectByType<Text>();
        allGroundPieces = FindObjectsOfType<GroundPiece>();
		if(levelText!=null)levelText.text = "Level "+(lvlCount+1);
    }

    private void Awake()
    {
        if (singleton == null)
            singleton = this;
        else if (singleton != this)
            Destroy(gameObject);

        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnLevelFinishedLoading;
    }

    private void OnLevelFinishedLoading(Scene scene, LoadSceneMode mode)
    {
        SetupNewLevel();
    }

    public void CheckComplete()
    {
        bool isFinished = true;

        for (int i = 0; i < allGroundPieces.Length; i++)
        {
            if (allGroundPieces[i].isColored == false)
            {
                isFinished = false;
                break;
            }
        }

        if (isFinished)
            NextLevel();
    }

    private void NextLevel()
    {
		Debug.Log("Finding next level");
		lvlCount += 1;
        SceneManager.LoadScene(lvlCount%MAX_LEVELCOUNT);
		//SceneManager.GetActiveScene().buildIndex + 1
    }

}
