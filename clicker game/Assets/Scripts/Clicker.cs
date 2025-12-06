using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Clicker : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text upgradePointText;
    public TMP_Text messageText;

    private float score = 0;
    private int clickValue = 1;
    public float passiveRate = 1f;
    private int upgradeCost = 10;

    private float passiveTimer = 0f;
    private float autoSaveTimer = 0f;
    private float messageTimer = 0f;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LoadGame();
        UpdateUI();
    }

    void Update()
    {
        passiveTimer += Time.deltaTime;
        if (passiveTimer >= 1f)
        {
            score += passiveRate;
            passiveTimer = 0f;
            UpdateUI();
        }
        
        autoSaveTimer += Time.deltaTime;
        if (autoSaveTimer >= 30f)
        {
            SaveGame();
            autoSaveTimer = 0f;
        }

        if (messageText.gameObject.activeSelf)
        {
            messageTimer += Time.deltaTime;
            if (messageTimer >= 2f)
            {
                messageText.gameObject.SetActive(false);
                messageTimer = 0f;
            }
        }
    }

    public void Click()
    {
        score += clickValue;
        UpdateUI();
    }

    public void Upgrade()
    {
        if (score >= upgradeCost)
        {
            score -= upgradeCost;
            clickValue *= 2;
            passiveRate += 0.5f;
            upgradeCost *= 2;
            UpdateUI();
        }
    }

    public void SaveGame()
    {
        PlayerPrefs.SetFloat("score", score);
        PlayerPrefs.SetInt("clickValue", clickValue);
        PlayerPrefs.SetFloat("passiveRate", passiveRate);
        PlayerPrefs.SetInt("upgradeCost", upgradeCost);
        PlayerPrefs.Save();
        
        ShowMessage("Game Saved");
    }

    public void LoadGame()
    {
        score = PlayerPrefs.GetFloat("score", 0);
        clickValue = PlayerPrefs.GetInt("clickValue", 1);
        passiveRate = PlayerPrefs.GetFloat("passiveRate", 0);
        upgradeCost = PlayerPrefs.GetInt("upgradeCost", 10);
        UpdateUI();
        
        ShowMessage("Game Loaded");
    }

    public void ResetGame()
    {
        PlayerPrefs.DeleteAll();
        score = 0;
        clickValue = 1;
        passiveRate = 0;
        upgradeCost = 10;
        UpdateUI();
        ShowMessage("Game Reset");
    }
    
    void UpdateUI()
    {
        scoreText.text = "Score: " + Mathf.FloorToInt(score);
        upgradePointText.text = "Upgrade (Cost: " + upgradeCost + ")";
    }

    void ShowMessage(string msg)
    {
        messageText.text = msg;
        
        messageText.gameObject.SetActive(true);
        messageTimer = 0f;
    }
}
