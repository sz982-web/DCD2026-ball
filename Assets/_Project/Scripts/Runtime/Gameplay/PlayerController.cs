using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerController : MonoBehaviour
{
    public float speed = 10f;

    private Rigidbody rb;
    private Vector2 moveInput;
    private InputAction moveAction;
    private int score = 0;
    public TextMeshProUGUI scoreText;

    //public TextMeshProUGUI winText;
    public GameObject winPanel;
    public int targetScore = 3;

    public AudioClip 收集音效;
    public AudioClip 贏的音效;
    
    //私有變數
    private bool isGameWin = false;
    
    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        moveAction = InputSystem.actions.FindAction("Move");
    }
    
    private void Start()
    {
        UpdateScoreUI();
        //winText.gameObject.SetActive(false);
        
    }

    void OnEnable()
    {
        moveAction.Enable();
    }

    void OnDisable()
    {
        moveAction.Disable();
    }

    void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {
        if (isGameWin==false)
        {
            Vector3 movement = new Vector3(moveInput.x, 0f, moveInput.y);

            rb.AddForce(movement * speed);
        }
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PickUp"))
        {
            //游戲更新
            UpdateScoreUI(); //更新畫面
            CheckWinCondition(); //更新結束調整
            
            other.gameObject.SetActive(false); //調整物件
            
        }
    }

    private void UpdateScoreUI()
    {
        if (isGameWin == false)  // 尚未 Win（false）
        {
            score++;

            GameDB.Audio.Play(收集音效);
            scoreText.text = "Score: " + score;
        }
        
    }
    
    private void CheckWinCondition()
    {
        //如果已經Win，就跳過
        if (isGameWin)
        {
            return;  //跳過，下面不執行
        }
        if (score >= targetScore)
        {
            isGameWin = true;
            GameDB.Audio.Play(贏的音效);
            winPanel.gameObject.SetActive(true);
        }
    }
}
