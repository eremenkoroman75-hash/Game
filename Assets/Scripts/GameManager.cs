using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public Health player1Health;
    public Health player2Health;

    public TextMeshProUGUI player1HPText;
    public TextMeshProUGUI player2HPText;
    public TextMeshProUGUI winnerText;

    private bool gameOver = false;

    void Update()
    {
        // Обновление HP на экране
        player1HPText.text = "P1 HP: " + player1Health.currentHealth;
        player2HPText.text = "P2 HP: " + player2Health.currentHealth;

        // Проверка победы
        if (!gameOver)
        {
            if (player1Health.currentHealth <= 0)
            {
                gameOver = true;
                winnerText.text = "Player 2 Wins! Press R";
            }
            else if (player2Health.currentHealth <= 0)
            {
                gameOver = true;
                winnerText.text = "Player 1 Wins! Press R";
            }
        }

        // Рестарт
        if (gameOver && Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}