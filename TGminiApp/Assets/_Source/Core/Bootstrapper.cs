using Feaature.Gameplay.Data;
using Feaature.UI;
using Services.Database;
using Firebase.Auth;
using UnityEngine;

namespace Core
{
    public class Bootstrapper : MonoBehaviour
    {
        [SerializeField] private ClickerManager clickerManager;
        [SerializeField] private LeaderboardUIController leaderboardUIController;
        [SerializeField] private ScoreUIController scoreUIController;
        [SerializeField] private AuthUIController authUIController;

        private Score _score;
        private ScoreDatabaseService _databaseService;

        private void Awake()
        {
            FirebaseAuth.DefaultInstance.SignOut();

            _score = new Score();
            _databaseService = new ScoreDatabaseService();

            clickerManager.Init(_score);
            leaderboardUIController.Init(_score, _databaseService);
            scoreUIController.Init(_score);
        }

        private void OnEnable()
        {
            authUIController.OnAuthCompleted += InitGame;
        }

        private void OnDisable()
        {
            authUIController.OnAuthCompleted -= InitGame;
        }

        private async void InitGame()
        {
            int loadedScore = await _databaseService.LoadUserScoreAsync();
            _score.LoadScore(loadedScore);
        }

        private async void OnApplicationQuit() => await _databaseService.SaveScoreAsync(_score.CurrentValue);
        private async void OnApplicationPause(bool pause) { if (pause) await _databaseService.SaveScoreAsync(_score.CurrentValue); }
    }
}