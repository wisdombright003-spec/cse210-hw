using System.Formats.Asn1;
using System.Globalization;
using System.Linq.Expressions;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;
    private string currentfilename = "";


    public GoalManager()
    {
        _goals = new List<Goal>();
    }
    private void AddGoal(Goal goal)
    {
        _goals.Add(goal);
    }

    public void Menu()
    {
        while(true)
        {
            Console.Clear();
            Console.WriteLine("Menu option:");
            Console.WriteLine("1. Create new Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goal");
            Console.WriteLine("5. Record Event");
            Console.WriteLine("6. Delete Goal");
            Console.WriteLine("7. Check Goal statistic");
            Console.WriteLine("8. Quit");
            Console.Write("Enter your choice ");
            int choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                CreateGoal();
            }
            else if (choice == 2)
            {
                ListGoalDetails();
            }
            else if (choice == 3)
            {
                SaveFile(ref currentfilename);
            }
            else if (choice == 4)
            {
                Load(ref currentfilename);
            }
            else if (choice == 5)
            {
                RecordEvent();
            }
            else if (choice == 6)
            {
                DeleteGoal();
            }
            else if (choice == 7)
            {
                DisplayGoalStatistics();
            }
            else if (choice == 8)
            {
                return;
            }
        }
    }

    private void ShowSpinnner(int seconds = 10)
    {
        DateTime startTime =DateTime.Now;
        DateTime endTime = startTime.AddSeconds(seconds);

        List<string> animationStrings = new List<string>();
            animationStrings.Add("|");
            animationStrings.Add("/");
            animationStrings.Add("-");
            animationStrings.Add("\\");
            animationStrings.Add("|");
            animationStrings.Add("-");
            animationStrings.Add("\\");

        while (DateTime.Now < endTime)  // This enable it to do what ever it is doing in a particular time frame
        {
            foreach (string s in animationStrings)
            {
                Console.Write(s);
                Thread.Sleep(200); 
                Console.Write("\b \b");
            }   
        }
    }

    private void DotAnimation(int seconds = 5)
    {
        DateTime startTime =DateTime.Now;
        DateTime endTime = startTime.AddSeconds(seconds);
        while (DateTime.Now < endTime) 
        {
            int dotsprinted = 0;

            // print up to 5 dots
            for (int i = 5; i > 0; i--)
            {
                if (DateTime.Now >= endTime)
                {
                    break;
                }
                Console.Write(".");
                dotsprinted++;
                Thread.Sleep(200); 
            }
            // Clean/erase the that were printed
            for (int i = 0; i < dotsprinted; i++)
            {
                Console.Write("\b \b");
                Thread.Sleep(100); 
            }
        }
    }

    private void DisplayPlayerInfo()
    {
        Console.WriteLine($"Total score is {_score}");
    }

    private void ListGoalName()
    {
        foreach(Goal goal in _goals)
        {
            Console.WriteLine(goal.GetName());
        }
    }

    private void ListGoalDetails()
    {
        Console.Clear();
        int number = 1;
        Console.WriteLine($"---------------Goals created-------------------");
        Console.WriteLine($"{_goals.Count} goal created:");
        Console.WriteLine();
        foreach(Goal goal in _goals)
        {
            if (goal.IsComplete() == true)
            {
                Console.WriteLine($"{number++}.  [☑️] {goal.GetDetailsString()}");
            }
            else
            {
                Console.WriteLine($"{number++}.  [⌛️] {goal.GetDetailsString()}");
            }
        }
        Console.WriteLine();
        DisplayPlayerInfo();
        Console.Write("Press enter to continue");
        Console.ReadLine();
    }
    private void CreateGoal()
    {

        while(true)
        {
            Console.Clear();
            Console.WriteLine("What type of goal will you like to create?");
            Console.WriteLine("1. Simple Goal");
            Console.WriteLine("2. Eternal Goal");
            Console.WriteLine("3. Checklist Goal");
            Console.WriteLine("4. Quit");
            Console.WriteLine();
            Console.Write("Enter your choice ");
            int choice = int.Parse(Console.ReadLine());


             switch (choice)
            {
                case 1:
                    Console.Clear();
                    Console.Write("Creating Simple Goal");
                    //DotAnimation(); Console.WriteLine();
                    Console.WriteLine();

                    Console.Write("What is the name of your goal? ");
                    string name = Console.ReadLine();

                    Console.Write("What is your goal description? ");
                    string description = Console.ReadLine();

                    Console.Write("What many point is this goal worth? ");
                    int point = int.Parse(Console.ReadLine());
                    
                    AddGoal(new SimpleGoal(name, description, point));
                    break;

                case 2:
                    Console.Clear();
                    Console.Write("Creating Eternal Goal");
                    //DotAnimation(); Console.WriteLine();
                    Console.WriteLine();

                    Console.Write("What is the name of your goal? ");
                    string ename = Console.ReadLine();

                    Console.Write("What is your goal description? ");
                    string edescription = Console.ReadLine();

                    Console.Write("What many point is this goal worth? ");
                    int epoint = int.Parse(Console.ReadLine());
                    
                    AddGoal(new EternalGoal(ename, edescription, epoint));
                    break;

                case 3:
                    Console.Clear();

                    Console.WriteLine();

                    Console.Write("What is the name of your goal? ");
                    string cname = Console.ReadLine();

                    Console.Write("What is your goal description? ");
                    string cdescription = Console.ReadLine();

                    Console.Write("What many point is this goal worth? ");
                    int cpoint = int.Parse(Console.ReadLine());

                    Console.Write("How many times must complete the goal? ");
                    int target = int.Parse(Console.ReadLine());

                    Console.Write("How many bonus point will you receive? ");
                    int bonus = int.Parse(Console.ReadLine());
                    
                    AddGoal(new CheckListGoal(cname, cdescription, cpoint, target, bonus));
                    break;

                case 4:
                  Console.Write("Creating Goal");
                  DotAnimation(); Console.WriteLine();
                  return;
            }
            
        }
        
    }

    private void RecordEvent()
    {
        Console.Clear();
        int number = 1;
        Console.WriteLine("---------------Which goal have you accomplished--------------");
        Console.WriteLine();
        foreach(Goal goal in _goals)
        {
            Console.WriteLine(number + "." + goal.GetName());
            number++;
        }
        while(true)
        {
            Console.Write("Enter the goal number ");
            int goalNumber = int.Parse(Console.ReadLine());
            if (goalNumber <= _goals.Count)
            {
                goalNumber -= 1;  // to get list index

                bool wasCompleted = _goals[goalNumber].IsComplete(); // to know is it is true or false

                // To call the selected goal
                _goals[goalNumber].RecordEvent(); // Record all the selected goal

                if (_goals[goalNumber] is CheckListGoal checklist)  // checks if the selected goal is a CheckList, regardless of whether it is complete
                {
                    // Award regular points if it wasn't already complete
                    if (!wasCompleted)
                    {
                        _score += _goals[goalNumber].GetPoint(); //award Checklist goal
                    }
                    // Award bonus when it becomes complete for the first time
                    if (!wasCompleted && _goals[goalNumber].IsComplete())
                    {
                        
                        _score += checklist.GetBonus();
                    }
                }

                else if (!wasCompleted)
                {
                    // Award points for SimpleGoal and EternalGoal 
                    _score += _goals[goalNumber].GetPoint(); // award other goal
                    
                } 
                break;
            }
            
            else
            {
                Console.WriteLine("Invalid number, choose from the number listed");
            } 
        }
        SaveToFile(currentfilename);
        
    }

    private void SaveToFile(string filename)
    { 
       using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);
            // visit each  object on the list
            foreach (Goal x in _goals)
            {
                outputFile.WriteLine(x.GetstringRepresentation());
            }
        }
        Console.Write("Saving");
        ShowSpinnner();
    }

    private  void ReadFromFile(string filename)
    {

       _goals.Clear();
       string[] lines = System.IO.File.ReadAllLines(filename);

       // Retrive the score from the first line
       _score = int.Parse(lines[0]);

       bool skipFirstLine = true;

       foreach(string line in lines)
        {
            if (skipFirstLine)
            {
                skipFirstLine = false;
                continue;
            }
            if (string.IsNullOrWhiteSpace(line)) continue;

            // Seperate the Goal type from the rest
           string[] parts = line.Split(':'); // divide the line only at the first comma
           string goalType = parts[0];
           if (parts.Length != 2)
            {
                continue;
            }

           
           // Seperate the Goal name from the rest
           string[] _name = parts[1].Split(';');
           if (parts.Length > 4)
            {
                continue;
            }
           string name = _name[0].Trim();

            // Seperate the description name from the rest
           string description = _name[1].Trim();

           // Seperate the point from the rest
           int point = int.Parse(_name[2].Trim());

           // check if whether the Goal has _isComplete
            if (goalType == "Simple Goal")
            {
                // Seperate the isComplete from the rest
                bool complete = bool.Parse(_name[3].Trim());

                Goal goal = new SimpleGoal(name, description, point, complete);
                
                _goals.Add(goal);

            }

            // check if whether the Goal has amountcompleted, target, bonus as in checklist goal
            else if (goalType == "Checklist Goal")
            {
                int amountCompleted = int.Parse(_name[3].Trim());

                int target = int.Parse(_name[4].Trim());

                int bonus = int.Parse(_name[5].Trim());

                Goal goal = new CheckListGoal(name, description, point, target, bonus, amountCompleted);
                _goals.Add(goal);
            }
            else if (goalType == "Eternal Goal")
            {
                Goal goal = new EternalGoal(name, description, point);
                _goals.Add(goal);
            }

        }
        Console.Write($"Loading goal");
        ShowSpinnner(); Console.WriteLine();
    }

    private void SaveFile(ref string currentfilename)
    {
        string filename = "";

            // Check if it the first time 
        if (string.IsNullOrEmpty(currentfilename))
        {
            Console.Write("Name the file: ");
            currentfilename = Console.ReadLine() + ".csv";
            filename = currentfilename;
        }
            else
        {
            // Atomatically use the existing journal file
            filename = currentfilename;
        }
        SaveToFile(filename);
    }
    private void Load(ref string currentfilename )
    {
        while (string.IsNullOrWhiteSpace(currentfilename) || !File.Exists(currentfilename)) // while the filename is empty or don't exit loop
        {
            Console.Write("Enter file name: ");
            currentfilename = Console.ReadLine() + ".csv";
            if (!File.Exists(currentfilename))
            {
               Console.WriteLine("File do not exist");
            }
        }
        ReadFromFile(currentfilename);
    }

    private void DeleteGoal()
    {
        
        Console.Clear();
        int number = 1;
        Console.WriteLine("---------------Which goal do you want to delete--------------");
        Console.WriteLine();
        foreach(Goal goal in _goals)
        {
            Console.WriteLine(number + "." + goal.GetName());
            number++;
        }
        int goalNumber;
        while(true)
        {
            Console.Write("Enter the goal number ");
            goalNumber = int.Parse(Console.ReadLine());
            if (goalNumber <= _goals.Count)
            {
                goalNumber -= 1;  // to get list index

                // To delete selected goal
                _goals.RemoveAt(goalNumber); 
                break;
            }
            else
            {
                Console.WriteLine("Invalid number, choose from the number listed");
            }

        }
        SaveToFile(currentfilename);
    }

    private void DisplayGoalStatistics()
    {
        Console.Clear();
        int totalGoals = _goals.Count;
        int completedGoals = 0;
        int incompleteGoals = 0;

        foreach (Goal goal in _goals)
        {
            if (goal.IsComplete()) //If the answer is true, increase completedGoals by 1.
            {
                completedGoals++;
            }
            else  // If the answer is false, increase completedGoals by 1.
            {
                incompleteGoals++;
            }
        }

        Console.WriteLine("\n====== GOAL STATISTICS ======");
        Console.WriteLine($"Total Goals: {totalGoals}");
        Console.WriteLine($"Completed Goals: {completedGoals}");
        Console.WriteLine($"Incomplete Goals: {incompleteGoals}");
        Console.WriteLine($"Total Score: {_score}");
        Console.WriteLine("=============================");
        Console.WriteLine();
        Console.WriteLine("Press enter to continue ");
        Console.ReadLine();
    }
}