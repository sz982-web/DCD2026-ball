using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class S1Mgr : MonoBehaviour
{
    public Button btnMain;
    public Button btnRestart;
    public Button btnBackToMenu;
    
    public TextMeshProUGUI scoreText;
    public GameObject winPanel;
    
    
    
    void Start()
    {
        btnMain.onClick.AddListener(OnMainClick);
        btnRestart.onClick.AddListener(OnRestartClick);
        btnBackToMenu.onClick.AddListener(OnMainClick);  //跟 btnMain 同一個方法即可
        
        winPanel.gameObject.SetActive(false);  //關閉結束畫面的面板
        GameDB.isGameOver = false;  //設定遊戲尚未結束
        GameDB.CurrentScore = 0;  //清空目前分數
    }

 
    void Update()
    {
        if (GameDB.isGameOver == false)
        {
            scoreText.text = "Score: " + GameDB.CurrentScore;   
        }
       
        winPanel.gameObject.SetActive(GameDB.isGameOver);
        
    }
    
    private void OnRestartClick()
    {
        SceneManager.LoadScene("S1");
    }

    private void OnMainClick()
    {
        SceneManager.LoadScene("S0");
    }
}
