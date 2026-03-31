namespace Project.Scripts.Core
{
    public static class GameMath
    {
        public static bool CheckAnswer(int num1, int num2, string op, int userAnswer)
        {
            int correctAnswer = 0;

            switch (op)
            {
                case "+":
                    correctAnswer = num1 + num2;
                    break;
                case "-":
                    correctAnswer = num1 - num2;
                    break;
                case "*":
                    correctAnswer = num1 * num2;
                    break;
                case "/":
                    if (num2 == 0) return false; 
                    correctAnswer = num1 / num2;
                    break;
                default:
                    return false;
            }

            return userAnswer == correctAnswer;
        }
    }
}