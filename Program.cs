Random randNumber = new Random();

string[] previousGuesses = new string[10];

PrintStartMessage();

PlayGame();
GameOver();

void PlayGame()
{
    int guessNumber = 1;
    var answer = GetRandomNumber(1,101);

    for (int i = 0; i < previousGuesses.Length; i++)
    {
        if (guessNumber == 10)
        {
            Console.WriteLine("Final Guess:");
        }
        else
        {
            Console.WriteLine($"Guess #{guessNumber}:");
        }
        
        int guess = -1;
        while (guess == -1)
        {
            var guess = GetUserGuess();
        }
        
        previousGuesses[i] = CheckGuess(guess, answer);
        Console.WriteLine(previousGuesses[i]);
        Console.WriteLine("");
        
        if (previousGuesses.Contains("Correct!"))
        {
            Console.WriteLine("You Win!");
            return;
        }
        
        guessNumber ++;
    }

}

void PrintStartMessage()
{
    Console.WriteLine("I'm thinking of a number between 1 and 100...");
    Console.WriteLine("You have 10 chances to guess the right number.");
}

int GetRandomNumber(int a, int b)
{
    return randNumber.Next(a,b);
}

string CheckGuess(int guess, int answer)
{
    if (guess > answer)
    {
        return "Too high";
    }
    else if (guess < answer)
    {
        return "Too low";
    }
    else
    {
        return "Correct!";
    }
}

int GetUserGuess()
{
    bool validInput = false;
    while (validInput == false)
    {
        Console.WriteLine("What is your guess?");
        
        try
        {
            string? userInput = Console.ReadLine();
            int guess = int.Parse(userInput);
            validInput = true;
            return guess;
        }
        catch (FormatException ex)
        {
            Console.WriteLine(ex.Message);
            return guess = -1
        }
        return guess;
    }
}    

void GameOver()
{
    Console.WriteLine("Game Over");
}