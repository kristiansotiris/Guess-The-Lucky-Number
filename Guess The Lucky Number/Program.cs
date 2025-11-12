namespace LuckyGuessNumber
{
    class Program
    {
        static void Main(string[] args)
        {
            int luckyNumber = GetLuckyNumber();

            do
            {

               
                Console.WriteLine("Enter Your Guess");
                string userInput = Console.ReadLine() ?? "";

                bool isValidGuess = int.TryParse(userInput, out int userGuess);
                if (isValidGuess)
                {

                    if(userGuess > luckyNumber)
                    {
                        Console.WriteLine("Your Guess Is Too High");
                        continue;

                    }else if(userGuess < luckyNumber)
                    {
                        Console.WriteLine("Your Guess Is Too Low");
                        continue;
                    }
                    else if(userGuess == luckyNumber)
                    {
                        Console.WriteLine("Congratulations! You Guessed It Right!");
                        break;
                    }

                }

            } while (true);
        }


        public static int GetLuckyNumber()
        {
            Random random = new Random();
            int randomNumber = random.Next(1, 11);
            return randomNumber;
        }
    }
}