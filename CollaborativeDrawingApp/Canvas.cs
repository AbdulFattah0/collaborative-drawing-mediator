using System;
using System.Collections.Generic;

/**
 * Class Name: Canvas
 * Purpose: Manages the shared drawing surface, notifies users of changes, and handles undo/redo using memento pattern.
 * Coder: Abdul Marouf
 * Date: August 4, 2025
 */

namespace CollaborativeDrawingApp
{
    public interface ICanvasObserver
    {
        void Update(string message);
    }

    public class Canvas
    {
        private List<string> shapes;
        private List<ICanvasObserver> observers;
        private CanvasCaretaker caretaker;

        public Canvas()
        {
            shapes = new List<string>();
            observers = new List<ICanvasObserver>();
            caretaker = new CanvasCaretaker();
            caretaker.Initialize(shapes); 
        }

        /*Method Name: AddObserver
       *Purpose: Adds a user to the list of observers to be notified of canvas changes.
       *Accepts: ICanvasObserver observer
       *Returns: void
       */
        public void AddObserver(ICanvasObserver observer)
        {
            if (!observers.Contains(observer))
            {
                observers.Add(observer);
            }
        }

        /*Method Name: NotifyObservers
        *Purpose: Sends a message to all observers except the one who triggered the change.
        *Accepts: string message, string excludeUser
        *Returns: void
        */
        public void NotifyObservers(string message, string excludeUser = null)
        {
            foreach (var observer in observers)
            {
                if (observer is User user && user.Name != excludeUser)
                {
                    user.Update(message);
                }
            }
        }

        /*Method Name: DrawShape
        *Purpose: Adds a shape to the canvas and notifies other users.
        *Accepts: string shape, string triggeringUser
        *Returns: void
        */
        public void DrawShape(string shape, string triggeringUser)
        {
            shapes.Add(shape);
            caretaker.SaveState(shapes);
            NotifyObservers(shape, triggeringUser);
        }

        /*Method Name: Undo
        *Purpose: Reverts the canvas to the previous state and notifies observers.
        *Accepts: none
        *Returns: void
        */
        public void Undo()
        {
            if (caretaker.CanUndo())
            {
                string undoneShape = shapes.Count > 0 ? shapes[^1] : "last action";
                shapes = caretaker.Undo(shapes);
                Console.WriteLine($"Last action undone: {undoneShape}");
                NotifyObservers($"undo {undoneShape}");
            }
            else
            {
                Console.WriteLine("Nothing to undo.");
            }
        }

        /*Method Name: Redo
        *Purpose: Restores a previously undone state and notifies observers.
        *Accepts: none
        *Returns: void
        */
        public void Redo()
        {
            if (caretaker.CanRedo())
            {
                shapes = caretaker.Redo(shapes);
                string redoneShape = shapes.Count > 0 ? shapes[^1] : "last action";
                Console.WriteLine($"Last action redone: {redoneShape}");
                NotifyObservers($"redo {redoneShape}");
            }
            else
            {
                Console.WriteLine("Nothing to redo.");
            }
        }


        /*Method Name: GetLastShape
        *Purpose: Retrieves the last shape in the canvas.
        *Accepts: none
        *Returns: string
        */
        private string GetLastShape()
        {
            if (shapes.Count == 0)
                return "last action";

            return shapes[^1]; // Last element
        }
    }
}
