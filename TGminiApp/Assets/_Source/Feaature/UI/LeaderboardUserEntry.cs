using TMPro;
using UnityEngine;

namespace Feaature.UI
{
    public class LeaderboardUserEntry : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI emailText;
        [SerializeField] private TextMeshProUGUI valueText;

        public void Init(string email, int score)
        {
            emailText.text = email;
            valueText.text = $"Score: {score}";
        }
    }
}