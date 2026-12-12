using System.Threading.Channels;

namespace Capstone_Project_Jeoprady_Game
{
    internal class Program
    {
  
        
        enum QUESTIONS
        {
            Geography100Q = 10,
            Geography100A = 11,
            Geography200Q = 12,
            Geography200A = 13,
            Geography300Q = 14,
            Geography300A = 15,
            Geography400Q = 16,
            Geography400A= 17,
            Geography500Q= 18,
            Geography500A= 19,
            Literature100Q, //20
            Literature100A,
            Literature200Q,
            Literature200A,
            Literature300Q,
            Literature300A,
            Literature400Q,
            Literature400A,
            Literature500Q,
            Literature500A,
            Pop100Q, //30
            Pop100A,
            Pop200Q,
            Pop200A,
            Pop300Q,
            Pop300A,
            Pop400Q,
            Pop400A,
            Pop500Q,
            Pop500A,
            US100Q, //40
            US100A,
            US200Q,
            US200A,
            US300Q,
            US300A,
            US400Q,
            US400A,
            US500Q,
            US500A,
            Sports100Q, //50
            Sports100A,
            Sports200Q,
            Sports200A,
            Sports300Q,
            Sports300A,
            Sports400Q,
            Sports400A,
            Sports500Q,
            Sports500A,
            Utah100Q, //60
            Utah100A,
            Utah200Q,
            Utah200A,
            Utah300Q,
            Utah300A,
            Utah400Q,
            Utah400A,
            Utah500Q,
            Utah500A, //69
            FinalJeopardyQ,
            FinalJeopardyA
            



        }
        enum CATAGORIES
        {
            Geography = 10,
            Literature = 20,
            PopCulture = 30,
            UShistory = 40,
            Sports =50,
            Utah = 60
        }
        enum POINTS
        {
            _100 = 0,
            _200 = 2,
            _300 = 4,
            _400 = 6,
            _500 = 8
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to JeopardySim!");

            var playersPoints = new Dictionary<string, int>();

            playersPoints = PlayerEntry(playersPoints);

            string? playersReady = null;
            while (playersReady != "START")
            {

                Console.WriteLine("--Players List--");

                foreach (var name in playersPoints)
                {
                    Console.WriteLine($" {name.Key}: {name.Value}");
                }
                Console.WriteLine("");
                Console.WriteLine("Type 'start' to begin or 'more players' to add more players");
                playersReady = Console.ReadLine()!.Trim().ToUpper();

                if (playersReady == "MORE PLAYERS")
                {
                    playersPoints = PlayerEntry(playersPoints);

                }
            }



            var questions = new Dictionary<int, string>();
            questions = DifficultyLevel();

            //Daily Double Randomizer
            Random rand = new Random();
            int dailyDouble = rand.Next(1,7)*10+rand.Next(5)*2;



            var finalStats = new Dictionary<string, string>();
            finalStats = QuestionSelect(playersPoints, questions, dailyDouble);

            Thread.Sleep(1000);
            Console.WriteLine("");
            Console.WriteLine("");
            Console.WriteLine("");

            Console.WriteLine("========== Final Stats ==========");

            foreach (var player in finalStats)
            {
                string[] stats = (player.Value).Split(';');
                
                
                Console.WriteLine($"     -- {player.Key} --     ");
                foreach (var stat in stats)
                {
                    Console.WriteLine($"{stat}");
                    Thread.Sleep(100);
                }
                Console.WriteLine("");
                Console.WriteLine("|=================================|");
                Console.WriteLine("");
                Thread.Sleep(300);

            }



        }


        /* List:
        Players names
            Dictionary stores players names and scores.
            2nd dictionary stores player correct and incorrect answers
            Display final score at end
            Allow new game or replay with the same players
            use i++ or .next to go through player turns
        Difficulty Method
            3 difficulty levels
            Different questions/answers dictionaries for each level
        Interface that displays a jeoprady-like format
            Use a while loop
            Enter catagory for x amount of points

        */

        static Dictionary<string,string> QuestionSelect(Dictionary<string,int> playersPoints, Dictionary<int,string> questions,int dailyDouble)
        {
            var questionsDisplay = new Dictionary<int, string>
            {
                //Geography
                [(int)QUESTIONS.Geography100Q] = "$100",
                [(int)QUESTIONS.Geography200Q] = "$200",
                [(int)QUESTIONS.Geography300Q] = "$300",
                [(int)QUESTIONS.Geography400Q] = "$400",
                [(int)QUESTIONS.Geography500Q] = "$500",

                //Literature
                [(int)QUESTIONS.Literature100Q] = "$100",
                [(int)QUESTIONS.Literature200Q] = "$200",
                [(int)QUESTIONS.Literature300Q] = "$300",
                [(int)QUESTIONS.Literature400Q] = "$400",
                [(int)QUESTIONS.Literature500Q] = "$500",

                //Pop Culture
                [(int)QUESTIONS.Pop100Q] = "$100",
                [(int)QUESTIONS.Pop200Q] = "$200",
                [(int)QUESTIONS.Pop300Q] = "$300",
                [(int)QUESTIONS.Pop400Q] = "$400",
                [(int)QUESTIONS.Pop500Q] = "$500",

                //US History
                [(int)QUESTIONS.US100Q] = "$100",
                [(int)QUESTIONS.US200Q] = "$200",
                [(int)QUESTIONS.US300Q] = "$300",
                [(int)QUESTIONS.US400Q] = "$400",
                [(int)QUESTIONS.US500Q] = "$500",

                //Sports
                [(int)QUESTIONS.Sports100Q] = "$100",
                [(int)QUESTIONS.Sports200Q] = "$200",
                [(int)QUESTIONS.Sports300Q] = "$300",
                [(int)QUESTIONS.Sports400Q] = "$400",
                [(int)QUESTIONS.Sports500Q] = "$500",

                //Utah
                [(int)QUESTIONS.Utah100Q] = "$100",
                [(int)QUESTIONS.Utah200Q] = "$200",
                [(int)QUESTIONS.Utah300Q] = "$300",
                [(int)QUESTIONS.Utah400Q] = "$400",
                [(int)QUESTIONS.Utah500Q] = "$500",


            };

            


            var playersStats = new Dictionary<string, int>();

            //Correct count for each player
            foreach (var player in playersPoints)
            {
                playersStats.Add(player.Key+" Correct", 0);
            }
            //Wrong Count for each player
            foreach (var player in playersPoints)
            {
                playersStats.Add(player.Key + " Wrong", 0);
            }
            //Total question count
            foreach (var player in playersPoints)
            {
                playersStats.Add(player.Key + " Total Questions", 0);
            }




            int selectedCatagory = 0;
            int selectedPointValue = 0;
            int totalQuestions = 0;
            while (totalQuestions < 30)
            {

                foreach (var player in playersPoints)
                {

                    if (totalQuestions >= 30) break;


                    Console.WriteLine($"|Geography|Literature|Pop Culture|US History|Sports|Utah|");
                    Console.WriteLine($"|---------|----------|-----------|----------|------|----|");
                    Console.WriteLine($"|  {questionsDisplay.GetValueOrDefault((int)QUESTIONS.Geography100Q, "XXXX")}   |   {questionsDisplay.GetValueOrDefault((int)QUESTIONS.Literature100Q, "XXXX")}   |   {questionsDisplay.GetValueOrDefault((int)QUESTIONS.Pop100Q, "XXXX")}    |   {questionsDisplay.GetValueOrDefault((int)QUESTIONS.US100Q, "XXXX")}   | {questionsDisplay.GetValueOrDefault((int)QUESTIONS.Sports100Q, "XXXX")} |{questionsDisplay.GetValueOrDefault((int)QUESTIONS.Utah100Q, "XXXX")}|");
                    Console.WriteLine($"|  {questionsDisplay.GetValueOrDefault((int)QUESTIONS.Geography200Q, "XXXX")}   |   {questionsDisplay.GetValueOrDefault((int)QUESTIONS.Literature200Q, "XXXX")}   |   {questionsDisplay.GetValueOrDefault((int)QUESTIONS.Pop200Q, "XXXX")}    |   {questionsDisplay.GetValueOrDefault((int)QUESTIONS.US200Q, "XXXX")}   | {questionsDisplay.GetValueOrDefault((int)QUESTIONS.Sports200Q, "XXXX")} |{questionsDisplay.GetValueOrDefault((int)QUESTIONS.Utah200Q, "XXXX")}|");
                    Console.WriteLine($"|  {questionsDisplay.GetValueOrDefault((int)QUESTIONS.Geography300Q, "XXXX")}   |   {questionsDisplay.GetValueOrDefault((int)QUESTIONS.Literature300Q, "XXXX")}   |   {questionsDisplay.GetValueOrDefault((int)QUESTIONS.Pop300Q, "XXXX")}    |   {questionsDisplay.GetValueOrDefault((int)QUESTIONS.US300Q, "XXXX")}   | {questionsDisplay.GetValueOrDefault((int)QUESTIONS.Sports300Q, "XXXX")} |{questionsDisplay.GetValueOrDefault((int)QUESTIONS.Utah300Q, "XXXX")}|");
                    Console.WriteLine($"|  {questionsDisplay.GetValueOrDefault((int)QUESTIONS.Geography400Q, "XXXX")}   |   {questionsDisplay.GetValueOrDefault((int)QUESTIONS.Literature400Q, "XXXX")}   |   {questionsDisplay.GetValueOrDefault((int)QUESTIONS.Pop400Q, "XXXX")}    |   {questionsDisplay.GetValueOrDefault((int)QUESTIONS.US400Q, "XXXX")}   | {questionsDisplay.GetValueOrDefault((int)QUESTIONS.Sports400Q, "XXXX")} |{questionsDisplay.GetValueOrDefault((int)QUESTIONS.Utah400Q, "XXXX")}|");
                    Console.WriteLine($"|  {questionsDisplay.GetValueOrDefault((int)QUESTIONS.Geography500Q, "XXXX")}   |   {questionsDisplay.GetValueOrDefault((int)QUESTIONS.Literature500Q, "XXXX")}   |   {questionsDisplay.GetValueOrDefault((int)QUESTIONS.Pop500Q, "XXXX")}    |   {questionsDisplay.GetValueOrDefault((int)QUESTIONS.US500Q, "XXXX")}   | {questionsDisplay.GetValueOrDefault((int)QUESTIONS.Sports500Q, "XXXX")} |{questionsDisplay.GetValueOrDefault((int)QUESTIONS.Utah500Q, "XXXX")}|");
                    Console.WriteLine($"|---------|----------|-----------|----------|------|----|");
                    
                    int selectedQuestion;

                    while (true)
                    {
                        selectedCatagory = AskCatagory(player);
                        selectedPointValue = AskPoints(player);
                        selectedQuestion = selectedCatagory + selectedPointValue;

                        if (questionsDisplay[selectedQuestion] != "XXXX") break;
                        Console.WriteLine("That question was already answered. Pick again.");

                    }

                    int questionAnswer = selectedQuestion + 1;
                    int possiblePoints = 0;
                    if (selectedPointValue == (int)POINTS._500)
                    {
                        possiblePoints = 500;
                    }
                    else if (selectedPointValue == (int)POINTS._400)
                    {
                        possiblePoints = 400;

                    }
                    else if (selectedPointValue == (int)POINTS._300)
                    {
                        possiblePoints = 300;

                    }
                    else if (selectedPointValue == (int)POINTS._200)
                    {
                        possiblePoints = 200;

                    }
                    else
                    {
                        possiblePoints = 100;
                    }




                    if (selectedQuestion == dailyDouble)
                    {

                        Console.WriteLine("----DAILY DOUBLE----");
                        Thread.Sleep(2000);
                        Console.WriteLine("Points for this question are doubled!! Good Luck!!");
                        Console.WriteLine("");
                        Thread.Sleep(1000);
                        Console.WriteLine($"{player.Key}, you chose {Enum.GetName((CATAGORIES)selectedCatagory!)} for {(Enum.GetName((POINTS)selectedPointValue!))!.Replace('_', '$')}");
                        Console.WriteLine("");
                        Console.WriteLine("(Remember to phrase your answer as a question and use punctuation.)");
                        Console.WriteLine("Clue: This planet is known as the Red Planet.• ");
                        Console.WriteLine("Response: What is Mars?");
                        Console.WriteLine("");
                        Thread.Sleep(2500);
                        Console.WriteLine("---------------------------------------------------------------------------------------------------------------------------------------------");
                        Console.WriteLine($"{questions[selectedQuestion]}");
                        Console.WriteLine("---------------------------------------------------------------------------------------------------------------------------------------------");
                        Console.WriteLine("");
                        Thread.Sleep(2500);
                        Console.WriteLine("Enter your answer:");
                        Console.WriteLine("");
                        string playerResponse = Console.ReadLine()!.Trim().ToUpper();


                        if (playerResponse == (questions[questionAnswer]).ToUpper())
                        {
                            Console.WriteLine($"Correct! You earned {2 * possiblePoints}!");

                            playersPoints[player.Key] = playersPoints[player.Key] + possiblePoints + possiblePoints;
                            playersStats[(player.Key + " Correct")] = playersStats[(player.Key + " Correct")] + 1;
                            playersStats[player.Key + " Total Questions"] = playersStats[player.Key + " Total Questions"] + 1;
                        }
                        else
                        {
                            Console.WriteLine($"Incorrect! You lost ${2*possiblePoints}.");
                            playersPoints[player.Key] = playersPoints[player.Key] - possiblePoints - possiblePoints;

                            playersStats[(player.Key + " Wrong")] = playersStats[(player.Key + " Wrong")] + 1;
                            playersStats[player.Key + " Total Questions"] = playersStats[player.Key + " Total Questions"] + 1;


                        }
                    }


                    else
                    {

                        Console.WriteLine($"{player.Key}, you chose {Enum.GetName((CATAGORIES)selectedCatagory!)} for {(Enum.GetName((POINTS)selectedPointValue!))!.Replace('_', '$')}");
                        Console.WriteLine("");
                        Console.WriteLine("(Remember to phrase your answer as a question and use punctuation.)");
                        Console.WriteLine("(Example ->)");
                        Console.WriteLine("(Clue: This planet is known as the Red Planet.•)");
                        Console.WriteLine("(Response: What is Mars?)");
                        Console.WriteLine("");
                        Thread.Sleep(1500);
                        Console.WriteLine("------------------------------------------------------");
                        Console.WriteLine($"{questions[selectedQuestion]}");
                        Console.WriteLine("------------------------------------------------------");
                        Console.WriteLine("");
                        Thread.Sleep(2000);
                        Console.WriteLine("Enter your answer:");
                        Console.WriteLine("");
                        string playerResponse = Console.ReadLine()!.Trim().ToUpper();


                        if (playerResponse == (questions[questionAnswer]).ToUpper())
                        {
                            Console.WriteLine($"Correct! You earned ${possiblePoints}!");

                            playersPoints[player.Key] = playersPoints[player.Key] + possiblePoints;
                            playersStats[(player.Key + " Correct")] = playersStats[(player.Key + " Correct")] + 1;
                            playersStats[player.Key + " Total Questions"] = playersStats[player.Key + " Total Questions"] + 1;
                        }
                        else
                        {
                            Console.WriteLine($"Incorrect! You lost ${possiblePoints}.");
                            playersPoints[player.Key] = playersPoints[player.Key] - possiblePoints;

                            playersStats[(player.Key + " Wrong")] = playersStats[(player.Key + " Wrong")] + 1;
                            playersStats[player.Key + " Total Questions"] = playersStats[player.Key + " Total Questions"] + 1;


                        }
                    }



                    Console.WriteLine("");
                    Console.WriteLine("------CURRENT SCORES------");
                    Console.WriteLine("|");
                    foreach (var score in playersPoints)
                    {
                        Console.WriteLine($"|{score.Key}: {score.Value}");
                    }
                    Console.WriteLine("|________________________________________________________");
                    Console.WriteLine("");


                    questionsDisplay[selectedQuestion] = "XXXX";
                    totalQuestions++;

                }

            }


            Console.WriteLine("");
            Console.WriteLine("");
            Console.WriteLine("==================================================================");
            Thread.Sleep(200);
            Console.WriteLine("=========================                =========================");
            Thread.Sleep(200);
            Console.WriteLine("==========              - Final Jeopardy -              ==========");
            Thread.Sleep(200);
            Console.WriteLine("===                                                            ===");
            Thread.Sleep(200);
            Console.WriteLine("");
            Console.WriteLine("For this final question everyone will get to bet any number of points they have earned.");
            Thread.Sleep(400);
            Console.WriteLine("If you answer correctly I'll double the points you bet.");
            Thread.Sleep(300);
            Console.WriteLine("But if you answer wrong you lose everything you bet.");
            Thread.Sleep(200);
            Console.WriteLine("Make your bets wisely...");

            var playerBets = new Dictionary<string, int>();

            foreach (var player in playersPoints)
            {
                bool validBet = false;

                while (validBet == false)
                {
                    Console.WriteLine($"{player.Key}, you have ${player.Value} available.");
                    Console.WriteLine("How many points do you wish to bet?");
                    Console.WriteLine("(Remember, you can't bet more points than you have. If you do you will be told to try again.)");

                    bool betParse = int.TryParse(Console.ReadLine()!.Trim().ToUpper(), out int bet);

                    int maxbet = Math.Max(0, player.Value);

                    if (betParse && bet <= maxbet && bet >=0)
                    {
                        Console.WriteLine($"You bet ${bet}.");
                        playerBets.Add(player.Key, bet);
                        validBet = true;
                    }
                    else
                    {
                        Console.WriteLine("Invalid Entry, try again.");
                        Console.WriteLine("(Remember, you can't bet more points than you have. If you do you will be told to try again.)");
                        Console.WriteLine("");
                    }
                }


            }

            Console.WriteLine("|---------- Bets list ----------|");
            Console.WriteLine("");
            foreach (var bet in playerBets)
            {
                Console.WriteLine($"{bet.Key} bet {bet.Value}");
            }
            Console.WriteLine("|-------------------------------|");
            var playerAnswers = new Dictionary<string, string>();





            Console.WriteLine("Now for the final question.");
            Console.WriteLine("After I ask the question you will each be given the opportunity to answer.");
            Console.WriteLine("When you are ready press ENTER to continue.");
            Console.ReadLine();

            Console.WriteLine("");
            Console.WriteLine("==================================================================");
            Console.WriteLine("==========              - Final Jeopardy -              ==========");
            Thread.Sleep(200);
            Console.WriteLine($"{questions[(int)QUESTIONS.FinalJeopardyQ]}");
            Console.WriteLine("");
            Console.WriteLine("==================================================================");

            foreach (var player in playersPoints)
            {
                Console.WriteLine($"{player.Key}, enter your answer below.");
                string finalAnswer = Console.ReadLine()!.Trim().ToUpper();

                if (finalAnswer == questions[(int)QUESTIONS.FinalJeopardyA].Trim().ToUpper())
                {
                    Console.WriteLine($"Correct {player.Key}! You earned ${playerBets[player.Key]*2}!");

                    playersPoints[player.Key] = playersPoints[player.Key] + (playerBets[player.Key] * 2);
                    playersStats[(player.Key + " Correct")] = playersStats[(player.Key + " Correct")] + 1;
                    playersStats[player.Key + " Total Questions"] = playersStats[player.Key + " Total Questions"] + 1;

                }
                else
                {
                    Console.WriteLine($"Incorrect {player.Key}! You lost ${playerBets[player.Key]}!");
                    playersPoints[player.Key] = playersPoints[player.Key] - playerBets[player.Key];

                    playersStats[(player.Key + " Wrong")] = playersStats[(player.Key + " Wrong")] + 1;
                    playersStats[player.Key + " Total Questions"] = playersStats[player.Key + " Total Questions"] + 1;

                }

            }



            var finalStats = new Dictionary<string, string>();

            foreach (var player in playersPoints)
            {
                finalStats.Add(player.Key, ("Points: $"+player.Value+";" + 
                    "Total Questions Answered: " + playersStats[player.Key + " Total Questions"] +";" +
                    "Correct Answers: " + playersStats[(player.Key + " Correct")] + ";" +
                    "Wrong Answers: " + playersStats[(player.Key + " Wrong")] + ";" ) 
                    );
            }


            return finalStats;


        }

        private static int AskCatagory(KeyValuePair<string, int> player)
        {
            while (true)
            {
                Console.WriteLine($"{player.Key} - Select a category. (eg. Literature)");
                string catagorySelection = Console.ReadLine()!.Trim().ToUpper();

                switch (catagorySelection)
                {
                    case "GEOGRAPHY": return (int)CATAGORIES.Geography;
                    case "LITERATURE": return (int)CATAGORIES.Literature;
                    case "POP CULTURE": return (int)CATAGORIES.PopCulture;
                    case "US HISTORY": return (int)CATAGORIES.UShistory;
                    case "SPORTS": return (int)CATAGORIES.Sports;
                    case "UTAH": return (int)CATAGORIES.Utah;

                }

                Console.WriteLine("Invalid Entry. Try Again.");
                Console.WriteLine("(Make sure you spelled the catagory right.)");
                Console.WriteLine("");


            }

        }

        private static int AskPoints(KeyValuePair<string, int> player)
        {
            while (true)
            {
                Console.WriteLine($"{player.Key} - Select a point value (eg. $200)");
                string pointSelection = Console.ReadLine()!.Trim().ToUpper();

                switch (pointSelection)
                {
                    case "$100": case "100": return (int)POINTS._100;
                    case "$200": case "200": return (int)POINTS._200;
                    case "$300": case "300": return (int)POINTS._300;
                    case "$400": case "400": return (int)POINTS._400;
                    case "$500": case "500": return (int)POINTS._500;

                }

                Console.WriteLine("Invalid Entry. Try Again.");
                Console.WriteLine("(Input '$100' or '100' NOT 'one hundred')");
                Console.WriteLine("");

            }
        }




        static Dictionary<string,int> PlayerEntry(Dictionary<string, int> playersPoints)
        {
            Console.WriteLine("Enter the player(s) name");

            while (true)
            {
                string nameCapture = Console.ReadLine()!.Trim().ToUpper();

                if (nameCapture == "ALL IN")
                {
                    if (playersPoints.Count == 0)
                    {
                        Console.WriteLine("You need at least one player before you can continue.");
                        continue;
                    }
                    break;
                }

                if (string.IsNullOrWhiteSpace(nameCapture))
                {
                    Console.WriteLine("No name was entered. Try again.");
                    continue;
                }

                if (playersPoints.ContainsKey(nameCapture))
                {
                    Console.WriteLine("That name is already in use. Try again.");
                    continue;
                }

                playersPoints.Add(nameCapture, 0);
                if (nameCapture != "ALL IN")
                {
                    Console.WriteLine("Enter the player's name or type 'all in' to continue");
                }
            }

            return playersPoints;
        
        }



        static Dictionary<int,string> DifficultyLevel()
        {
            var EasyGame = new Dictionary<int, string>
            {
                //Geography
                [(int)QUESTIONS.Geography100Q] = "This river, the longest in North America, shares its name with a U.S. state.",
                [(int)QUESTIONS.Geography100A] = "What is the Missouri River?",

                [(int)QUESTIONS.Geography200Q] = "This ocean is the largest and deepest on Earth.",
                [(int)QUESTIONS.Geography200A] = "What is the Pacific Ocean?",

                [(int)QUESTIONS.Geography300Q] = "Paris is the capital city of this European country.",
                [(int)QUESTIONS.Geography300A] = "What is France?",

                [(int)QUESTIONS.Geography400Q] = "This imaginary line divides the Earth into the Northern and Southern Hemispheres.",
                [(int)QUESTIONS.Geography400A] = "What is the Equator?",

                [(int)QUESTIONS.Geography500Q] = "Mount Everest is located in this Asian mountain range.",
                [(int)QUESTIONS.Geography500A] = "What are the Himalayas?",


                //Literature
                [(int)QUESTIONS.Literature100Q] = "This boy wizard attended Hogwarts School of Witchcraft and Wizardry.",
                [(int)QUESTIONS.Literature100A] = "Who is Harry Potter?",
                [(int)QUESTIONS.Literature200Q] = "Dr. Seuss created this green character who tried to steal Christmas from Whoville.",
                [(int)QUESTIONS.Literature200A] = "Who is the Grinch?",
                [(int)QUESTIONS.Literature300Q] = "In The Lion, the Witch and the Wardrobe, four siblings enter Narnia through this piece of furniture.",
                [(int)QUESTIONS.Literature300A] = "What is a wardrobe?",
                [(int)QUESTIONS.Literature400Q] = "William Shakespeare wrote this famous tragedy about two \"star-crossed lovers\" in Verona.",
                [(int)QUESTIONS.Literature400A] = "What is Romeo and Juliet?",
                [(int)QUESTIONS.Literature500Q] = "Katniss Everdeen volunteers as tribute in this dystopian novel by Suzanne Collins.",
                [(int)QUESTIONS.Literature500A] = "What is The Hunger Games?",

                //Pop Culture
                [(int)QUESTIONS.Pop100Q] = "This singer's massive 2023–2024 global concert tour was called The Eras Tour.",
                [(int)QUESTIONS.Pop100A] = "Who is Taylor Swift?",
                [(int)QUESTIONS.Pop200Q] = "In the Star Wars franchise, this small green Jedi Master speaks in reversed sentence structure.",
                [(int)QUESTIONS.Pop200A] = "Who is Yoda?",
                [(int)QUESTIONS.Pop300Q] = "This yellow sponge lives in a pineapple under the sea in Bikini Bottom.",
                [(int)QUESTIONS.Pop300A] = "Who is SpongeBob SquarePants?",
                [(int)QUESTIONS.Pop400Q] = "Released in 2023, this Margot Robbie film became a cultural phenomenon alongside Oppenheimer.",
                [(int)QUESTIONS.Pop400A] = "What is Barbie?",
                [(int)QUESTIONS.Pop500Q] = "This British rock band featured John Lennon, Paul McCartney, George Harrison, and Ringo Starr.",
                [(int)QUESTIONS.Pop500A] = "Who are The Beatles?",

                //US History 
                [(int)QUESTIONS.US100Q] = "He served as the first President of the United States.",
                [(int)QUESTIONS.US100A] = "Who is George Washington?",
                [(int)QUESTIONS.US200Q] = "The United States celebrates its independence from Great Britain on this date every year.",
                [(int)QUESTIONS.US200A] = "What is July 4th?",
                [(int)QUESTIONS.US300Q] = "Abraham Lincoln delivered this famous short speech in Pennsylvania during the Civil War in 1863.",
                [(int)QUESTIONS.US300A] = "What is the Gettysburg Address?",
                [(int)QUESTIONS.US400Q] = "On July 20, 1969, this American astronaut became the first person to walk on the Moon.",
                [(int)QUESTIONS.US400A] = "Who is Neil Armstrong?",
                [(int)QUESTIONS.US500Q] = "In 1773, American colonists dumped chests of this beverage into Boston Harbor to protest British taxes.",
                [(int)QUESTIONS.US500A] = "What is tea?",

                //Sports
                [(int)QUESTIONS.Sports100Q] = "In this sport, a player scores a touchdown worth six points.",
                [(int)QUESTIONS.Sports100A] = "What is football?",
                [(int)QUESTIONS.Sports200Q] = "NBA legend Michael Jordan won six championships playing for this Chicago team.",
                [(int)QUESTIONS.Sports200A] = "What are the Chicago Bulls?",
                [(int)QUESTIONS.Sports300Q] = "Held every four years, these international athletic games feature Summer and Winter editions.",
                [(int)QUESTIONS.Sports300A] = "What are the Olympics?",
                [(int)QUESTIONS.Sports400Q] = "In baseball, a player hits one of these when they knock the ball out of the park with the bases loaded.",
                [(int)QUESTIONS.Sports400A] = "What is a grand slam?",
                [(int)QUESTIONS.Sports500Q] = "This Swiss tennis star won 20 Grand Slam singles titles before retiring in 2022.",
                [(int)QUESTIONS.Sports500A] = "Who is Roger Federer?",

                //Utah
                [(int)QUESTIONS.Utah100Q] = "This city is the capital of Utah.",
                [(int)QUESTIONS.Utah100A] = "What is Salt Lake City?",
                [(int)QUESTIONS.Utah200Q] = "This large body of water in northern Utah is the largest saltwater lake in the Western Hemisphere.",
                [(int)QUESTIONS.Utah200A] = "What is the Great Salt Lake?",
                [(int)QUESTIONS.Utah300Q] = "Located near Moab, this national park is famous for Delicate Arch and over 2,000 natural stone arches.",
                [(int)QUESTIONS.Utah300A] = "What is Arches National Park?",
                [(int)QUESTIONS.Utah400Q] = "Utah's NBA team is known by this musical nickname.",
                [(int)QUESTIONS.Utah400A] = "What is the Utah Jazz?",
                [(int)QUESTIONS.Utah500Q] = "The state insect of Utah, featured on the state flag, is this industrious creature.",
                [(int)QUESTIONS.Utah500A] = "What is the honeybee?",


                //Final Jeopardy
                [(int)QUESTIONS.FinalJeopardyQ] = "Gifted by France in 1886, this copper statue stands on Liberty Island in New York Harbor.",
                [(int)QUESTIONS.FinalJeopardyA] = "What is the Statue of Liberty?"


            };


            var MediumGame = new Dictionary<int, string>
            {
                //Geography
                [(int)QUESTIONS.Geography100Q] = "This strait separates Alaska from Russia at their closest point.",
                [(int)QUESTIONS.Geography100A] = "What is the Bering Strait?",

                [(int)QUESTIONS.Geography200Q] = "Lake Titicaca sits on the border of Peru and this landlocked South American country.",
                [(int)QUESTIONS.Geography200A] = "What is Bolivia?",

                [(int)QUESTIONS.Geography300Q] = "Istanbul is the largest city in this transcontinental country, though Ankara is its capital.",
                [(int)QUESTIONS.Geography300A] = "What is Turkey?",

                [(int)QUESTIONS.Geography400Q] = "This African desert is the largest hot desert in the world.",
                [(int)QUESTIONS.Geography400A] = "What is the Sahara Desert?",

                [(int)QUESTIONS.Geography500Q] = "The Danube River flows through four European capital cities: Vienna, Bratislava, Budapest, and this Serbian capital.",
                [(int)QUESTIONS.Geography500A] = "What is Belgrade?",


                //Literature
                [(int)QUESTIONS.Literature100Q] = "Atticus Finch defends Tom Robinson in this 1960 Harper Lee novel.",
                [(int)QUESTIONS.Literature100A] = "What is To Kill a Mockingbird?",
                [(int)QUESTIONS.Literature200Q] = "Captain Ahab obsessively hunts a white whale in this Herman Melville classic.",
                [(int)QUESTIONS.Literature200A] = "What is Moby-Dick?",
                [(int)QUESTIONS.Literature300Q] = "George Orwell wrote this 1949 dystopian novel introducing \"Big Brother\" and the Thought Police.",
                [(int)QUESTIONS.Literature300A] = "What is 1984?",
                [(int)QUESTIONS.Literature400Q] = "F. Scott Fitzgerald set this 1925 novel on Long Island in the fictional towns of West Egg and East Egg.",
                [(int)QUESTIONS.Literature400A] = "What is The Great Gatsby?",
                [(int)QUESTIONS.Literature500Q] = "This author created the fantasy world of Roshar in The Way of Kings and the Mistborn series.",
                [(int)QUESTIONS.Literature500A] = "Who is Brandon Sanderson?",

                //Pop Culture
                [(int)QUESTIONS.Pop100Q] = "This Netflix sci-fi series is set in the 1980s in the fictional town of Hawkins, Indiana.",
                [(int)QUESTIONS.Pop100A] = "What is Stranger Things?",
                [(int)QUESTIONS.Pop200Q] = "Before going solo, Beyoncé was the lead singer of this R&B girl group.",
                [(int)QUESTIONS.Pop200A] = "What is Destiny's Child?",
                [(int)QUESTIONS.Pop300Q] = "In The Office (U.S.), Michael Scott works as regional manager of this fictional paper company.",
                [(int)QUESTIONS.Pop300A] = "What is Dunder Mifflin?",
                [(int)QUESTIONS.Pop400Q] = "This studio produced animated classics like Spirited Away, My Neighbor Totoro, and Princess Mononoke.",
                [(int)QUESTIONS.Pop400A] = "What is Studio Ghibli?",
                [(int)QUESTIONS.Pop500Q] = "This 1994 Quentin Tarantino film features interconnected stories starring John Travolta and Samuel L. Jackson.",
                [(int)QUESTIONS.Pop500A] = "What is Pulp Fiction?",

                //US History 
                [(int)QUESTIONS.US100Q] = "Purchased from France in 1803 for $15 million, this land deal roughly doubled the size of the United States.",
                [(int)QUESTIONS.US100A] = "What is the Louisiana Purchase?",
                [(int)QUESTIONS.US200Q] = "This 19th-century movement fought to end slavery in the United States.",
                [(int)QUESTIONS.US200A] = "What is abolitionism?",
                [(int)QUESTIONS.US300Q] = "Ratified in 1920, this Constitutional Amendment guaranteed American women the right to vote.",
                [(int)QUESTIONS.US300A] = "What is the 19th Amendment?",
                [(int)QUESTIONS.US400Q] = "Franklin D. Roosevelt's series of programs to combat the Great Depression was known by this two-word name.",
                [(int)QUESTIONS.US400A] = "What is the New Deal?",
                [(int)QUESTIONS.US500Q] = "This 1962 Cold War confrontation brought the U.S. and the Soviet Union to the brink of nuclear war over missiles 90 miles from Florida. ",
                [(int)QUESTIONS.US500A] = "What is the Cuban Missile Crisis?",

                //Sports
                [(int)QUESTIONS.Sports100Q] = "Known as 'The Great One,' this Canadian hockey player holds the NHL record for career goals and points.",
                [(int)QUESTIONS.Sports100A] = "Who is Wayne Gretzky?",
                [(int)QUESTIONS.Sports200Q] = "Every May, the Kentucky Derby is run at this famous racetrack in Louisville.",
                [(int)QUESTIONS.Sports200A] = "What is Churchill Downs?",
                [(int)QUESTIONS.Sports300Q] = "In golf, this term refers to a score of three strokes under par on a single hole.",
                [(int)QUESTIONS.Sports300A] = "What is an albatross?",
                [(int)QUESTIONS.Sports400Q] = "Simone Biles is the most decorated athlete in the history of this Olympic sport.",
                [(int)QUESTIONS.Sports400A] = "What is gymnastics?",
                [(int)QUESTIONS.Sports500Q] = "This soccer star won a record eighth Ballon d'Or award in 2023 after leading Argentina to a World Cup victory.",
                [(int)QUESTIONS.Sports500A] = "Who is Lionel Messi?",

                //Utah
                [(int)QUESTIONS.Utah100Q] = "In May 1869, the Golden Spike was driven at this northern Utah site to complete the First Transcontinental Railroad.",
                [(int)QUESTIONS.Utah100A] = "What is Promontory Summit?",
                [(int)QUESTIONS.Utah200Q] = "Salt Lake City hosted the Winter Olympic Games in this year.",
                [(int)QUESTIONS.Utah200A] = "What is 2002?",
                [(int)QUESTIONS.Utah300Q] = "Utah's 'Mighty 5' national parks include Arches, Canyonlands, Capitol Reef, Bryce Canyon, and this park in southwestern Utah.",
                [(int)QUESTIONS.Utah300A] = "What is Zion National Park?",
                [(int)QUESTIONS.Utah400Q] = "Founded by Robert Redford, this major independent film festival takes place every January in Park City.",
                [(int)QUESTIONS.Utah400A] = "What is the Sundance Film Festival?",
                [(int)QUESTIONS.Utah500Q] = "At 13,528 feet, this peak in the Uinta Mountains is the highest point in Utah.",
                [(int)QUESTIONS.Utah500A] = "What is Kings Peak?",


                //Final Jeopardy
                [(int)QUESTIONS.FinalJeopardyQ] = "Named after the Portuguese explorer who led the first expedition to circumnavigate the globe, this navigable sea route separates mainland South America from Tierra del Fuego.",
                [(int)QUESTIONS.FinalJeopardyA] = "What is the Strait of Magellan?"

            };


            var HardGame = new Dictionary<int, string>
            {
                //Geography
                [(int)QUESTIONS.Geography100Q] = "This enclave country is completely surrounded by South Africa.",
                [(int)QUESTIONS.Geography100A] = "What is Lesotho?",

                [(int)QUESTIONS.Geography200Q] = "The Atacama Desert, the driest non-polar desert in the world, lies primarily in this South American country.",
                [(int)QUESTIONS.Geography200A] = "What is Chile?",

                [(int)QUESTIONS.Geography300Q] = "This strait connects the Persian Gulf with the Gulf of Oman and is a vital global oil shipping route.",
                [(int)QUESTIONS.Geography300A] = "What is the Strait of Hormuz?",

                [(int)QUESTIONS.Geography400Q] = "Kamchatka, a volcanic peninsula in the Russian Far East, borders the Sea of Okhotsk and this sea to the east.",
                [(int)QUESTIONS.Geography400A] = "What is the Bering Sea?",

                [(int)QUESTIONS.Geography500Q] = "This island nation in the Indian Ocean, formerly known as Ceylon, lies just off the southeastern coast of India.",
                [(int)QUESTIONS.Geography500A] = "What is Sri Lanka?",


                //Literature
                [(int)QUESTIONS.Literature100Q] = "Fyodor Dostoevsky's Crime and Punishment follows Raskolnikov, a former student living in this Russian city.",
                [(int)QUESTIONS.Literature100A] = "What is St. Petersburg?",
                [(int)QUESTIONS.Literature200Q] = "Gabriel García Márquez's novel One Hundred Years of Solitude chronicles the Buendía family in this fictional Colombian town.",
                [(int)QUESTIONS.Literature200A] = "What is Macondo?",
                [(int)QUESTIONS.Literature300Q] = "In Dante's Inferno, this Roman poet serves as Dante's guide through Hell and Purgatory.",
                [(int)QUESTIONS.Literature300A] = "Who is Virgil?",
                [(int)QUESTIONS.Literature400Q] = "Mary Shelley conceived the idea for Frankenstein during an 1816 summer stay near this Swiss lake.",
                [(int)QUESTIONS.Literature400A] = "What is Lake Geneva?",
                [(int)QUESTIONS.Literature500Q] = "Cormac McCarthy's 1985 Western novel Blood Meridian features a terrifying, hairless antagonist known only by this title.",
                [(int)QUESTIONS.Literature500A] = "Who is The Judge?",

                //Pop Culture
                [(int)QUESTIONS.Pop100Q] = "In Breaking Bad, Walter White uses this German physicist's surname as his drug-kingpin alias.",
                [(int)QUESTIONS.Pop100A] = "What is Heisenberg?",
                [(int)QUESTIONS.Pop200Q] = "Bong Joon-ho's Parasite made history at the 2020 Oscars by becoming the first non-English-language film to win this top award.",
                [(int)QUESTIONS.Pop200A] = "What is Best Picture?",
                [(int)QUESTIONS.Pop300Q] = "Created by Markus Persson, this sandbox video game became the best-selling video game of all time.",
                [(int)QUESTIONS.Pop300A] = "What is Minecraft?",
                [(int)QUESTIONS.Pop400Q] = "David Lynch and Mark Frost created this surreal 1990s mystery series investigating the murder of Laura Palmer.",
                [(int)QUESTIONS.Pop400A] = "What is Twin Peaks?",
                [(int)QUESTIONS.Pop500Q] = "This 1977 Fleetwood Mac album, recorded amid band breakups, features 'Go Your Own Way' and 'Dreams.'",
                [(int)QUESTIONS.Pop500A] = "What is Rumours?",

                //US History 
                [(int)QUESTIONS.US100Q] = "This 1823 foreign policy doctrine warned European powers against further colonization in the Americas.",
                [(int)QUESTIONS.US100A] = "What is the Monroe Doctrine?",
                [(int)QUESTIONS.US200Q] = "Passed in 1882, this federal law was the first significant legislation restricting immigration into the United States based on nationality.",
                [(int)QUESTIONS.US200A] = "What is the Chinese Exclusion Act?",
                [(int)QUESTIONS.US300Q] = "This 1803 Supreme Court case established the principle of judicial review in the United States.",
                [(int)QUESTIONS.US300A] = "What is Marbury v. Madison?",
                [(int)QUESTIONS.US400Q] = "During World War II, the Allied invasion of Normandy on June 6, 1944, was codenamed Operation this.",
                [(int)QUESTIONS.US400A] = "What is Operation Overlord?",
                [(int)QUESTIONS.US500Q] = "This 19th-century political machine, led by 'Boss' Tweed, dominated New York City politics from Tammany Hall.",
                [(int)QUESTIONS.US500A] = "What is the Tweed Ring?",

                //Sports
                [(int)QUESTIONS.Sports100Q] = "In 1973, this thoroughbred racehorse won the Triple Crown, setting still-standing speed records in all three races.",
                [(int)QUESTIONS.Sports100A] = "Who is Secretariat?",
                [(int)QUESTIONS.Sports200Q] = "This boxer defeated George Foreman in the 1974 'Rumble in the Jungle' in Kinshasa, Zaire.",
                [(int)QUESTIONS.Sports200A] = "Who is Muhammad Ali?",
                [(int)QUESTIONS.Sports300Q] = "In Major League Baseball, this Hall of Famer holds the all-time career record for stolen bases with 1,406.",
                [(int)QUESTIONS.Sports300A] = "Who is Rickey Henderson?",
                [(int)QUESTIONS.Sports400Q] = "This country is home to the professional rugby team nicknamed the All Blacks.",
                [(int)QUESTIONS.Sports400A] = "What is New Zealand?",
                [(int)QUESTIONS.Sports500Q] = "In 1996, this track and field sprinter broke the 200-meter world record in Atlanta wearing iconic gold Nike spikes.",
                [(int)QUESTIONS.Sports500A] = "Who is Michael Johnson?",

                //Utah
                [(int)QUESTIONS.Utah100Q] = "Before becoming the state of Utah in 1896, early Latter-day Saint settlers proposed calling the vast region by this name, taken from the Book of Mormon.",
                [(int)QUESTIONS.Utah100A] = "What is Deseret?",
                [(int)QUESTIONS.Utah200Q] = "Located in Sanpete County, this historic sandstone building—completed in 1888—sits prominently on a hill overlooking Manti.",
                [(int)QUESTIONS.Utah200A] = "What is the Manti Utah Temple?",
                [(int)QUESTIONS.Utah300Q] = "In 1972, this Utah native and Atari co-founder helped launch the modern video game industry with Pong.",
                [(int)QUESTIONS.Utah300A] = "Who is Nolan Bushnell?",
                [(int)QUESTIONS.Utah400Q] = "This massive open-pit copper mine in the Oquirrh Mountains southwest of Salt Lake City is one of the largest human-made excavations in the world.",
                [(int)QUESTIONS.Utah400A] = "What is Kennecott Copper Mine?",
                [(int)QUESTIONS.Utah500Q] = "Established in 1915, this national monument straddling the Utah-Colorado border preserves hundreds of Jurassic-era fossils embedded in rock.",
                [(int)QUESTIONS.Utah500A] = "What is Dinosaur National Monument?",

                //Final Jeopardy
                [(int)QUESTIONS.FinalJeopardyQ] = "Published in 1854, this transcendentalist work chronicles Henry David Thoreau's two years, two months, and two days living simply in a cabin near a Massachusetts pond.",
                [(int)QUESTIONS.FinalJeopardyA] = "What is Walden?"
            };


            while (true)
            {
                Console.WriteLine("Which difficulty level would you like to play?");
                Console.WriteLine("Easy, Medium, or Hard?");
                Console.WriteLine("Enter your sellection (eg. 'hard')");
                Console.WriteLine("");

                string difficulty = Console.ReadLine()!.Trim().ToUpper();

                if (difficulty == "EASY")
                {
                    Console.WriteLine("Easy Game Selected. Have fun!");

                    return EasyGame;
                }
                else if (difficulty == "MEDIUM")
                {
                    Console.WriteLine("Medium Difficulty Selected. Good Luck!");

                    return MediumGame;
                }
                else if (difficulty == "HARD")
                {
                    
                    Console.WriteLine("Hard Game Selected. I hope you brought your thinking cap!!");

                    return HardGame;
                }
                Console.WriteLine("Invalid selection, try again.");
                Console.WriteLine("");
                Console.WriteLine("");


            }





        }

        
    }

}
