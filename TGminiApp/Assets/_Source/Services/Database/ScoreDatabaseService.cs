using Feaature.Gameplay.Data;
using Firebase.Auth;
using Firebase.Database;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Services.Database
{
    public class ScoreDatabaseService
    {
        private readonly DatabaseReference _dbReference;
        private readonly FirebaseAuth _auth;

        public ScoreDatabaseService()
        {
            _dbReference = FirebaseDatabase.DefaultInstance.RootReference;
            _auth = FirebaseAuth.DefaultInstance;
        }

        public async Task SaveScoreAsync(int currentScore)
        {
            var user = _auth.CurrentUser;

            if (user == null)
                return;

            await _dbReference.Child("users").Child(user.UserId).Child("score").SetValueAsync(currentScore);
        }

        public async Task<int> LoadUserScoreAsync()
        {
            var user = _auth.CurrentUser;

            if (user == null)
                return 0;

            var snapshot = await _dbReference.Child("users").Child(user.UserId).Child("score").GetValueAsync();

            if (snapshot.Exists && int.TryParse(snapshot.Value.ToString(), out int score))
            {
                return score;
            }

            return 0;
        }

        public async Task<List<UserData>> GetLeaderboardAsync(int topCount = 10)
        {
            var snapshot = await _dbReference.Child("users").OrderByChild("score").LimitToLast(topCount).GetValueAsync();
            var leaderboard = new List<UserData>();

            if (snapshot.Exists)
            {
                foreach (var childSnapshot in snapshot.Children)
                {
                    var json = childSnapshot.GetRawJsonValue();
                    var userData = JsonUtility.FromJson<UserData>(json);
                    if (userData != null)
                    {
                        leaderboard.Add(userData);
                    }
                }
            }

            leaderboard.Reverse();
            return leaderboard;
        }
    }
}