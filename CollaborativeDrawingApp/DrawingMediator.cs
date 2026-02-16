/**
 * Class Name: DrawingMediator
 * Purpose: Acts as the central coordinator between users and the canvas. 
 * It processes all commands and ensures loose coupling between components.
 * Coder: Abdul Marouf
 * Date: August 4, 2025
 */

using System;
using System.Collections.Generic;

namespace CollaborativeDrawingApp
{
    public class DrawingMediator
    {
        private Canvas canvas;
        private List<User> users;

        public DrawingMediator()
        {
            canvas = new Canvas();
            users = new List<User>();
        }

        /*Method Name: RegisterUser
        *Purpose: Registers a user with the mediator and connects them to the canvas as an observer.
        *Accepts: User user – the user to be registered.
        *Returns: void
        */
        public void RegisterUser(User user)
        {
            users.Add(user);
            user.SetMediator(this);
            canvas.AddObserver(user);
        }

        /*Method Name: RouteCommand
        *Purpose: Receives a user command and delegates it to the appropriate canvas action.
        *Accepts: string command – the user-typed input; User user – the sender of the command.
        *Returns: void
        */
        public void RouteCommand(string command, User user)
        {
            if (string.IsNullOrWhiteSpace(command)) return;

            if (command.StartsWith("draw "))
            {
                string shape = command.Substring(5).Trim();
                string formatted = ShapeFormatter.Format(shape);
                canvas.DrawShape(formatted, user.Name); 
            }
            else if (command == "undo")
            {
                canvas.Undo();
            }
            else if (command == "redo")
            {
                canvas.Redo();
            }
        }
    }
}
