using UnityEngine;

public class Game : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private StartScreen _startScreen;
    [SerializeField] private EndGameScreen _endGameScreen;
    [SerializeField] private EnemyGenerator _enemyGenerator;
    [SerializeField] private ObjectPool<Enemy> _enemyPool;
    [SerializeField] private ObjectPool<Bullet> _bulletPool;

    private void OnEnable()
    {
        _startScreen.PlayButtonClicked += OnPlayButtonClicked;
        _endGameScreen.RestartButtonClicked += OnRestartButtonClicked;
        _player.GameOver += OnGameOver;
    }

    private void OnDisable()
    {
        _startScreen.PlayButtonClicked -= OnPlayButtonClicked;
        _endGameScreen.RestartButtonClicked -= OnRestartButtonClicked;
        _player.GameOver -= OnGameOver;
    }

    private void Start()
    {
        Time.timeScale = 0;

        _endGameScreen.WindowGroup.blocksRaycasts = false;

        _startScreen.Open();
    }

    private void OnGameOver()
    {
        Time.timeScale = 0;

        _endGameScreen.Open();
    }

    private void OnPlayButtonClicked()
    {
        _startScreen.Close();

        _endGameScreen.WindowGroup.blocksRaycasts = true;

        StartGame();
    }

    private void OnRestartButtonClicked()
    {
        _endGameScreen.Close();

        StartGame();
    }

    private void StartGame()
    {
        Time.timeScale = 1;

        _player.Reset();
        _enemyPool.Reset();
        _bulletPool.Reset();
    }
}