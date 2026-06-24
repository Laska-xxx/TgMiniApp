using Feaature.Gameplay.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Feaature.UI
{
    public class ClickerManager : MonoBehaviour
    {
        [SerializeField] private int pointsPerClick = 1;
        [SerializeField] private Button clickButton;
        private Score _score;

        public void Init(Score score)
        {
            _score = score;
            clickButton.onClick.AddListener(OnClick);
        }

        private void OnClick()
        {
            if (_score != null)
            {
                _score.AddPoints(pointsPerClick);
            }
        }

        private void OnDestroy()
        {
            clickButton.onClick.RemoveListener(OnClick);
        }
    }
}