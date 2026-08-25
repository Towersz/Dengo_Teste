using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameState EstadoAtual { get; private set; }

    [SerializeField] private GameObject standbyPanel;
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject gamePanel;
    [SerializeField] private GameObject scorePanel;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;
    [SerializeField] private CartaManager cartaManager;
    [SerializeField] private TMP_Text pontuacaoText;

    bool jogadorVenceu;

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

            case GameState.Results:
                ShowResult();
                break;

            case GameState.Win:
                ShowWin();
                break;

            case GameState.Lost:
                ShowLost();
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

    public void ShowResultado(bool venceu, int pontos)
    {
        jogadorVenceu = venceu;

        pontuacaoText.text = pontos.ToString();

        ChangeState(GameState.Results);
    }

    public void Continue()
    {
        if (jogadorVenceu)
        {
            ChangeState(GameState.Win);
        }
        else
        {
            ChangeState(GameState.Lost);
        }
    }



    void ShowStandby()
        {
            standbyPanel.SetActive(true);
            menuPanel.SetActive(false);
            gamePanel.SetActive(false);
            scorePanel.SetActive(false);
            winPanel.SetActive(false);
            losePanel.SetActive(false);
        }

        void ShowMenu()
        {
            standbyPanel.SetActive(false);
            menuPanel.SetActive(true);
            gamePanel.SetActive(false);
            scorePanel.SetActive(false);
            winPanel.SetActive(false);
            losePanel.SetActive(false);
        }
        
        void StartPlay()
        {
            standbyPanel.SetActive(false);
            menuPanel.SetActive(false);
            gamePanel.SetActive(true);
            scorePanel.SetActive(false);
            winPanel.SetActive(false);
            losePanel.SetActive(false);
            cartaManager.IniciarJogo();
        }

   void ShowResult()
    {
        standbyPanel.SetActive(false);
        menuPanel.SetActive(false);
        gamePanel.SetActive(false);
        scorePanel.SetActive(true);
        winPanel.SetActive(false);
        losePanel.SetActive(false);
    }

        void ShowLost()
        {
            standbyPanel.SetActive(false);
            menuPanel.SetActive(false);
            gamePanel.SetActive(false);
            scorePanel.SetActive(false);
            winPanel.SetActive(false);
            losePanel.SetActive(true);
        }

        void ShowWin()
        {
            standbyPanel.SetActive(false);
            menuPanel.SetActive(false);
            gamePanel.SetActive(false);
            scorePanel.SetActive(false);
            winPanel.SetActive(true);
            losePanel.SetActive(false);
        }

}

