using UnityEngine;
using Project.Scripts.UI;

namespace Project.Scripts.Core
{
    public class GameController : MonoBehaviour
    {
        [SerializeField] private GameUIManager _uiManager;
        private QuestionModel _currentQuestion;

        private void Start()
        {
            CreateNewQuestion();
        }

        public void CreateNewQuestion()
        {
            // Yeni soru oluştur (Zorluk seviyesi: 1-10 arası sayılar)
            _currentQuestion = QuestionGenerator.Generate(1, 11);
            
            // UI'ı güncelle
            _uiManager.UpdateQuestionDisplay(
                _currentQuestion.Num1, 
                _currentQuestion.Num2, 
                _currentQuestion.Operation
            );
            
            _uiManager.ClearInput();
            _uiManager.HideFeedback(); // Yeni soruda tik/çarpı gizlensin
        }

        public void OnCheckButtonClicked()
        {
            if (int.TryParse(_uiManager.GetUserAnswer(), out int userAnswer))
            {
                // Statik GameMath sınıfını kullanarak kontrol et
                bool isCorrect = GameMath.CheckAnswer(
                    _currentQuestion.Num1, 
                    _currentQuestion.Num2, 
                    _currentQuestion.Operation, 
                    userAnswer
                );

                _uiManager.DisplayFeedback(isCorrect);

                if (isCorrect)
                {
                    // 1 saniye sonra yeni soruya geç (Invoke veya Coroutine ile)
                    Invoke(nameof(CreateNewQuestion), 1.0f);
                }
            }
        }
    }
}