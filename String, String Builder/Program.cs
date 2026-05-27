using System.Text;

namespace String__String_Builder
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Task 1
            Console.Write("Введіть рядок: ");
            string textForInsert = Console.ReadLine() ?? string.Empty;

            Console.Write("Введіть рядок для вставки: ");
            string insertText = Console.ReadLine() ?? string.Empty;

            Console.Write("Введіть позицію для вставки: ");
            int insertPosition = int.Parse(Console.ReadLine() ?? "0");

            if (insertPosition >= 0 && insertPosition <= textForInsert.Length)
            {
                string insertedResult = textForInsert.Insert(insertPosition, insertText);
                Console.WriteLine($"Результат: {insertedResult}");
            }
            else
            {
                Console.WriteLine("Некоректна позиція.");
            }

            // Task 2
            Console.Write("Введіть рядок для перевірки на паліндром: ");
            string palindromeText = Console.ReadLine() ?? string.Empty;
            string normalizedPalindromeText = palindromeText.Replace(" ", "").ToLower();
            char[] palindromeChars = normalizedPalindromeText.ToCharArray();
            Array.Reverse(palindromeChars);
            string reversedPalindromeText = new string(palindromeChars);

            if (normalizedPalindromeText == reversedPalindromeText)
            {
                Console.WriteLine("Рядок є паліндромом.");
            }
            else
            {
                Console.WriteLine("Рядок не є паліндромом.");
            }

            // Task 3
            Console.Write("Введіть текст: ");
            string letterText = Console.ReadLine() ?? string.Empty;
            int lowerLettersCount = 0;
            int upperLettersCount = 0;

            foreach (char symbol in letterText)
            {
                if (char.IsLower(symbol))
                {
                    lowerLettersCount++;
                }
                else if (char.IsUpper(symbol))
                {
                    upperLettersCount++;
                }
            }

            if (letterText.Length > 0)
            {
                double lowerLettersPercent = (double)lowerLettersCount / letterText.Length * 100;
                double upperLettersPercent = (double)upperLettersCount / letterText.Length * 100;

                Console.WriteLine($"Малі літери: {lowerLettersPercent:F2}%");
                Console.WriteLine($"Великі літери: {upperLettersPercent:F2}%");
            }
            else
            {
                Console.WriteLine("Текст порожній.");
            }

            // Task 4
            Console.Write("Введіть слова через пробіл: ");
            string[] words = (Console.ReadLine() ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries);

            Console.Write("Введіть обрану довжину слів: ");
            int selectedLength = int.Parse(Console.ReadLine() ?? "0");

            for (int i = 0; i < words.Length; i++)
            {
                if (words[i].Length == selectedLength && words[i].Length >= 3)
                {
                    words[i] = words[i].Remove(words[i].Length - 3) + "$$$";
                }
            }

            Console.WriteLine($"Результат: {string.Join(" ", words)}");

            // Task 5
            Console.Write("Введіть текст: ");
            string numberedText = Console.ReadLine() ?? string.Empty;
            string[] numberedWords = numberedText.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            Console.Write("Введіть номер слова: ");
            int wordNumber = int.Parse(Console.ReadLine() ?? "0");

            if (wordNumber > 0 && wordNumber <= numberedWords.Length)
            {
                Console.WriteLine($"Перша буква слова: {numberedWords[wordNumber - 1][0]}");
            }
            else
            {
                Console.WriteLine("Слова з таким номером немає.");
            }

            // Task 6
            Console.Write("Введіть рядок слів: ");
            string spacedText = Console.ReadLine() ?? string.Empty;
            string[] spacedWords = spacedText.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string changedText = string.Join("*", spacedWords);
            Console.WriteLine($"Результат: {changedText}");

            // Task 7
            StringBuilder builder = new StringBuilder();
            string currentWord;

            do
            {
                Console.Write("Введіть слово: ");
                currentWord = Console.ReadLine() ?? string.Empty;

                if (builder.Length > 0)
                {
                    builder.Append(", ");
                }

                builder.Append(currentWord);
            }
            while (!currentWord.EndsWith('.'));

            Console.WriteLine($"Результат: {builder}");
        }
    }
}
