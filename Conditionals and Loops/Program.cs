// Create more games in the other cases below
// Create an actual deck to make it more realistic

//Blackjack game variables

int totalPlayer = 0;
int totalDealer = 0;
int num = 0;
int tokens = 0;
string message = "";
string input = "";
string switchControl = "menu";
System.Random random = new System.Random();

while (true)
{
    Console.WriteLine("Welcome to the Menu");

    //buying tokens and placing bets can be added here
    Console.WriteLine("You need tokens to play " +
        "\nHow many tokens would you like?");
    tokens = int.Parse(Console.ReadLine()); // Only accepts int values

    for(int i=0; i < tokens; i++)
    {
        // Reset totals for new game
        totalDealer = 0;
        totalPlayer = 0;

        // Main menu and game selection
        switch (switchControl)
        {
            case "menu":
                Console.WriteLine("Type '21' to play Blackjack");
                switchControl = Console.ReadLine();
                i = i - 1; // To not consume a token on menu selection
                break;

            case "21":
                // gameplaying instructions
                do
                {
                    num = random.Next(1, 12);
                    totalPlayer = totalPlayer + num;
                    Console.WriteLine($"Your card is: {num}");
                    Console.WriteLine($"Your total is: {totalPlayer}");
                    Console.WriteLine("Would you like another card?");
                    input = Console.ReadLine();
                } while (input == "Yes" || input == "yes" || input == "y");

                //Generating dealer card total
                totalDealer = random.Next(16, 23);
                Console.WriteLine($"Dealer's total is: {totalDealer}");

                // Game outcome conditions
                if ((totalPlayer > totalDealer) && totalPlayer < 22)
                {
                    message = "Player wins!";
                    switchControl = "menu";
                }
                else if ((totalPlayer <= totalDealer) || totalPlayer > 21)
                {
                    message = "Dealer wins!";
                    switchControl = "menu";
                }
                else
                {
                    message = "Not a valid condition";
                }
                Console.WriteLine(message);
                break;

            default:
                Console.WriteLine("Not a valid command");
                break;
        }
    }
}