using System;
using EternalQuest;

/*
 * EXCEEDING REQUIREMENTS REPORT:
 * 1. Leveling and Titles System: The player levels up every 500 points and earns a
 *    thematic rank title (e.g., "Seeker", "Pathfinder", "Quest Champion", "Eternal Legend"),
 *    with an immediate celebration message whenever a new level is reached.
 * 2. Negative Goal (NegativeGoal): Allows users to create goals for unwanted habits that
 *    deduct points when a slip is recorded, while keeping the total score from dropping below zero.
 * 3. Structured File Persistence with Escaping: Saves each goal's class type and escapes
 *    delimiters so goal names and descriptions with special characters load cleanly without breaking the file.
 */

class Program
{
    static void Main(string[] args)
    {
       GoalManager manager = new GoalManager();
       
       manager.Start();
    }
}