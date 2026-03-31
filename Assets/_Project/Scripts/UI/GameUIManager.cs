using UnityEngine;
using UnityEngine.UI;
using TMPro; // TextMeshPro kullanımı standarttır

namespace Project.Scripts.UI
{
    public class GameUIManager : MonoBehaviour
    {
        [Header("Question Display")]
        [SerializeField] private TextMeshProUGUI _num1Text;
        [SerializeField] private TextMeshProUGUI _opText;
        [SerializeField] private TextMeshProUGUI _num2Text;

        [Header("Input Field")]
        [SerializeField] private TMP_InputField _answerInput;

        [Header("Feedback Settings")]
        [SerializeField] private Image _feedbackImage; // Sağ alttaki Image objesi
        [SerializeField] private Sprite _correctSprite; // Yeşil Tik PNG
        [SerializeField] private Sprite _wrongSprite;   // Kırmızı Çarpı PNG

        private void Awake()
        {
            HideFeedback();
        }

        public void UpdateQuestionDisplay(int n1, int n2, string op)
        {
            _num1Text.text = n1.ToString();
            _num2Text.text = n2.ToString();
            _opText.text = op;
        }

        public string GetUserAnswer() => _answerInput.text;

        public void ClearInput()
        {
            _answerInput.text = "";
            _answerInput.ActivateInputField(); // Klavyeyi/imleci hazır tutar
        }

        public void DisplayFeedback(bool isCorrect)
        {
            _feedbackImage.sprite = isCorrect ? _correctSprite : _wrongSprite;
            _feedbackImage.gameObject.SetActive(true);
        }
        public void HideFeedback() => _feedbackImage.gameObject.SetActive(false);
    }
}