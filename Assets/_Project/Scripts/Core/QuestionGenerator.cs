using UnityEngine;

namespace Project.Scripts.Core
{
    public static class QuestionGenerator
    {
        private static readonly string[] _operations = { "+", "-", "*", "/" };

        public static QuestionModel Generate(int min, int max)
        {
            int n1 = Random.Range(min, max);
            int n2 = Random.Range(min, max);
            string op = _operations[Random.Range(0, _operations.Length)];

            // Bölme işlemi için tam sayı kontrolü (Clean Code: Kullanıcıyı üzmeyelim)
            if (op == "/")
            {
                n1 = n1 * n2; // n1 her zaman n2'ye tam bölünür
                if (n2 == 0) n2 = 1; 
            }

            return new QuestionModel
            {
                Num1 = n1,
                Num2 = n2,
                Operation = op
            };
        }
    }
}