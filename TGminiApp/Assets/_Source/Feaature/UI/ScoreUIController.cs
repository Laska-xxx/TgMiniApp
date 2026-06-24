using Feaature.Gameplay.Data;
using TMPro;
using UnityEngine;

namespace Feaature.UI
{
    public class ScoreUIController : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI scoreText;
        private Score _score;
        public void Init(Score score)
        {
            _score = score;
            _score.OnScoreChanged += UpdateScoreText;
            UpdateScoreText(_score.CurrentValue);
        }
        private void UpdateScoreText(int score)
        {
            scoreText.text = score.ToString();
        }
    }
}