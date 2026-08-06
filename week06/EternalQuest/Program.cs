// For Creativity I added a level system that checks
// for the user's level in terms of how many points they have and displays it
// along with how many points are needed till the next level.
using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}