/**
 * Class Name: User
 * Purpose: Represents a user in the collaborative drawing app. Each user interacts with the canvas through the mediator and receives updates as an observer.
 * Coder: Abdul Marouf
 * Date: August 4, 2025
 */

using System;

namespace CollaborativeDrawingApp
{
    public class User : ICanvasObserver
    {
        private string name;
        private DrawingMediator? mediator;

        // Exposes the user's name for comparison and display
        public string Name => name;

        public User(string name)
        {
            this.name = name;
        }

        /*Method Name: SetMediator
        *Purpose: Links the user to a shared mediator for communication with the canvas.
        *Accepts: DrawingMediator mediator – the mediator instance to associate with this user.
        *Returns: void
        */
        public void SetMediator(DrawingMediator mediator)
        {
            this.mediator = mediator;
        }

        /*Method Name: Drew
        *Purpose: Displays a confirmation message after the user issues a draw command.
        *Accepts: string formattedShape – the description of the shape the user drew.
        *Returns: void
        */
        public void Drew(string formattedShape)
        {
            Console.WriteLine($"{name} drew {formattedShape}");
        }

        /*Method Name: Update
        *Purpose: Receives and displays updates from the canvas when changes occur.
        *Accepts: string message – the message from the canvas (e.g., shape drawn, undo, redo).
        *Returns: void
        */
        public void Update(string message)
        {
            if (!string.IsNullOrWhiteSpace(message))
            {
                Console.WriteLine($"{name} received update: {message}");
            }
        }
    }
}
