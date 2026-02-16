/**
 * Class Name: Program
 * Purpose: Runs the Collaborative Drawing App. Handles user input, validates commands, and delegates actions to the mediator.
 * Coder: Abdul Marouf
 * Date: August 4, 2025
 */

using System;

namespace CollaborativeDrawingApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            DrawingMediator mediator = new DrawingMediator();
            User userA = new User("UserA");
            User userB = new User("UserB");

            mediator.RegisterUser(userA);
            mediator.RegisterUser(userB);

            Console.WriteLine("Welcome to Collaborative Drawing App");
            Console.WriteLine("Commands: draw circle, draw rectangle, draw line, undo, redo, exit");


            while (true)
            {
                Console.WriteLine();
                Console.Write("UserA> ");
                string inputA = Console.ReadLine()?.Trim() ?? "";

                Console.Write("UserB> ");
                string inputB = Console.ReadLine()?.Trim() ?? "";

                if (inputA == "exit" || inputB == "exit")
                {
                    Console.WriteLine("Goodbye!");
                    break;
                }

                // Handle UserA input
                if (!string.IsNullOrEmpty(inputA))
                {
                    if (inputA.StartsWith("draw "))
                    {
                        string shapeDescription = inputA.Substring(5);
                        if (IsValidShapeCommand(shapeDescription))
                        {
                            string formatted = ShapeFormatter.Format(shapeDescription);
                            userA.Drew(formatted);
                            mediator.RouteCommand("draw " + shapeDescription, userA);
                        }
                        else
                        {
                            Console.WriteLine("UserA entered an invalid draw command.");
                        }
                    }
                    else if (inputA == "undo" || inputA == "redo")
                    {
                        mediator.RouteCommand(inputA, userA);
                    }
                    else
                    {
                        Console.WriteLine("UserA entered an unknown command.");
                    }
                }

                // Handle UserB input
                if (!string.IsNullOrEmpty(inputB))
                {
                    if (inputB.StartsWith("draw "))
                    {
                        string shapeDescription = inputB.Substring(5);
                        if (IsValidShapeCommand(shapeDescription))
                        {
                            string formatted = ShapeFormatter.Format(shapeDescription);
                            userB.Drew(formatted);
                            mediator.RouteCommand("draw " + shapeDescription, userB);
                        }
                        else
                        {
                            Console.WriteLine("UserB entered an invalid draw command.");
                        }
                    }
                    else if (inputB == "undo" || inputB == "redo")
                    {
                        mediator.RouteCommand(inputB, userB);
                    }
                    else
                    {
                        Console.WriteLine("UserB entered an unknown command.");
                    }
                }
            }
        }

        /*Method Name: IsValidShapeCommand
        *Purpose: Validates the shape command to ensure it has the correct number of arguments for each shape type.
        *Accepts: string input – the shape command without the "draw" prefix.
        *Returns: bool – true if the shape command is valid, false otherwise.
        */
        public static bool IsValidShapeCommand(string input)
        {
            string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return false;

            string type = parts[0].ToLower();

            return (type == "circle" && parts.Length == 4) ||
                   (type == "rectangle" && parts.Length == 5) ||
                   (type == "line" && parts.Length == 5);
        }
    }
}
