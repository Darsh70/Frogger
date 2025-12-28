using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    public static GameManager Insatance;

    public GameObject frogPrefab;
    public Transform spawnPoint;

    private FrogController currentFrog;

    private int score = 0;
    public UIDocument uiDocument;
    public Label scoreText;
    public Label completedLabel;

    void Awake()
    {
        if (Insatance == null) Insatance = this;
        else Destroy(gameObject);

        
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnFrog();
        scoreText = uiDocument.rootVisualElement.Q<Label>("ScoreLabel");
        completedLabel = uiDocument.rootVisualElement.Q<Label>("CompletedLabel");
        completedLabel.style.display = DisplayStyle.None;
    }

    public void SpawnFrog()
    {
        GameObject frog = Instantiate(frogPrefab, spawnPoint.position, Quaternion.identity);
        currentFrog = frog.GetComponent<FrogController>();

    }

    public void ReachedHome(FrogController frog)
    {
        score += 1;
        scoreText.text = score.ToString();
        frog.enabled = false;
        if (score < 3)
        {
            SpawnFrog();
        }
        else
        {
            LevelComplete();
        }
        
    }

    void LevelComplete()
    {
        completedLabel.style.display = DisplayStyle.Flex;
    }

}
