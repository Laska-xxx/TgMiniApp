using Feaature.UI;
using Services.Database;
using Feaature.Gameplay.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Feaature.UI
{
    public class LeaderboardUIController : MonoBehaviour
    {
        [SerializeField] private int leaderboardLength = 3;
        [SerializeField] private GameObject leaderboardPanel;
        [SerializeField] private Transform leadersContainer;
        [SerializeField] private LeaderboardUserEntry userPrefab;
        [SerializeField] private Button openLeaderboardButton;
        [SerializeField] private Button closeLeaderboardButton;

        private Score _score;
        private ScoreDatabaseService _dbService;

        public void Init(Score score, ScoreDatabaseService dbService)
        {
            _score = score;
            _dbService = dbService;
        }

        private void OnEnable()
        {
            openLeaderboardButton.onClick.AddListener(OpenLeaderboard);
            closeLeaderboardButton.onClick.AddListener(CloseLeaderboard);
        }

        private async void OpenLeaderboard()
        {
            await _dbService.SaveScoreAsync(_score.CurrentValue);

            foreach (Transform child in leadersContainer)
            {
                Destroy(child.gameObject);
            }

            var leaders = await _dbService.GetLeaderboardAsync(leaderboardLength);

            foreach (var user in leaders)
            {
                Instantiate(userPrefab, leadersContainer).Init(user.email, user.score);
            }

            leaderboardPanel.SetActive(true);
        }

        private void CloseLeaderboard()
        {
            leaderboardPanel.SetActive(false);
        }
    }
}