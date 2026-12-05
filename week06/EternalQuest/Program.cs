// EXCEEDING REQUIREMENTS:
// 1. Added functionality to save and load goals, including completion status, checklist progress, and total score.
// 2. Added the ability to delete existing goals.
// 3. Added a Goal Statistics feature to display total goals, completed goals, incomplete goals, and total score.
using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Menu();

    }
}