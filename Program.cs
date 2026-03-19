namespace hangmanGame;
using System.Text.RegularExpressions;
class Program
{
    static void Main(string[] args)
    {
        //Console.WriteLine("Hello, World!");
        string[] wordArray = new[] { "tea", "station", "apple", "currency", "radio" };

        // Pick a random word from the array.
        string randomWord = wordArray[new Random().Next(0, wordArray.Length - 1)];

        // Regex with valid characters (single character between a and z).
        var validAlphabets = new Regex("^[a-z]$");

        // Total number of lives.
        int totalLives = 10;

        // Empty array to store player's guesses.
        var emptyArray = new List<string>();
        Console.Write("Lets play Hangman game, enter your guess: ");
        while (totalLives != 0)
        {
            // Counter of characters left to guess.
            var charactersLeft = 0;
    
            // Loop through all the characters of the word
            foreach (var character in randomWord)
            {
                var letter = character.ToString();
        
                if (emptyArray.Contains(letter))
                {
                    Console.Write(letter);
                }
                else
                {
                    Console.Write("_");
                    charactersLeft++;
                }
            }
            Console.WriteLine(string.Empty);
            if (charactersLeft == 0)
            {
                break;
            }
    
            string userGuess = Console.ReadLine().ToLower();
            Console.WriteLine(string.Empty);

            //Condition for whole word 
            if (userGuess.Length > 1)
            {
                bool isEqual = Enumerable.SequenceEqual(userGuess, randomWord);
                totalLives--;
                if(isEqual)
                {
                    Console.WriteLine($"You entered {userGuess} and won!");
                    break;
                }
                else 
                {
                    Console.WriteLine($"You entered wrong word!");
                    continue;
                }
            }
            // Condition for single letter
            // Check if the submitted character is valid or not.
            if (!validAlphabets.IsMatch(userGuess))
            {
                //Check for invalid character.
                Console.WriteLine($"The letter {userGuess} is invalid. Try again.");
                continue;
            }

            //Check for letter already in array of used letters? 
            if (emptyArray.Contains(userGuess))
            {
                Console.WriteLine("You already entered this letter!");
                continue;
            }

            //Adding letter to array, if the letter has not already been used.
            emptyArray.Add(userGuess);
            if (!randomWord.Contains(userGuess))
            {
                totalLives--;
                if (totalLives > 0)
                {
                    Console.WriteLine($"The letter {userGuess} is not in the word. You have {totalLives} guesses left.");
                }
            }
        }

        if (totalLives > 0)
        {
            Console.WriteLine($"You won with {totalLives} guesses left!");
        }
        else
        {
            Console.WriteLine($"You lost! The word was {randomWord}.");   
        }

    }
}