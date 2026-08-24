using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameState EstadoAtual { get; private set; }

    [SerializeField] private GameObject standbyPanel;
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject gamePanel;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private CartaManager cartaManager;

    public void Start()
    {
        ChangeState(GameState.Standby);
    }

    public void ChangeState(GameState newState)
    {
        EstadoAtual = newState;

        switch (newState)
        {
            case GameState.Standby:
                ShowStandby();
                break;

            case GameState.Menu:
                ShowMenu();
                break;

            case GameState.Playing:
                StartPlay();
                break;

            case GameState.Result:
                ShowResults();
                break;
        }
    }

        public void GoToMenu()
    {
        ChangeState(GameState.Menu);
    }

    public void StartGame()
    {
        ChangeState(GameState.Playing);
    }

    public void Return()
    {
        ChangeState(GameState.Standby);
    }

    void ShowStandby()
        {
            standbyPanel.SetActive(true);
            menuPanel.SetActive(false);
            gamePanel.SetActive(false);
            resultPanel.SetActive(false);
        }

        void ShowMenu()
        {
            standbyPanel.SetActive(false);
            menuPanel.SetActive(true);
            gamePanel.SetActive(false);
            resultPanel.SetActive(false);
        }
        
        void StartPlay()
        {
            standbyPanel.SetActive(false);
            menuPanel.SetActive(false);
            gamePanel.SetActive(true);
            resultPanel.SetActive(false);
            cartaManager.IniciarJogo();
        }

        void ShowResults()
        {
            standbyPanel.SetActive(false);
            menuPanel.SetActive(false);
            gamePanel.SetActive(false);
            resultPanel.SetActive(true);
        }

    }

