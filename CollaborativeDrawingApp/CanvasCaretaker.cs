/**
 * Class Name: CanvasCaretaker
 * Purpose: Manages the history of canvas states for undo and redo functionality using the Memento pattern.
 * Coder: Abdul Marouf
 * Date: August 4, 2025
 */

using System.Collections.Generic;

namespace CollaborativeDrawingApp
{
    public class CanvasCaretaker
    {
        private Stack<List<string>> undoStack = new();
        private Stack<List<string>> redoStack = new();

        /*Method Name: SaveState
        *Purpose: Saves a snapshot of the current canvas state for future undo actions.
        *Accepts: List<string> currentState – the current list of drawn shapes.
        *Returns: void
        */
        public void SaveState(List<string> currentState)
        {
            undoStack.Push(new List<string>(currentState)); 
            redoStack.Clear(); 
        }

        /*Method Name: CanUndo
        *Purpose: Checks if there is a previous state available to undo.
        *Accepts: none
        *Returns: bool – true if undo is possible, false otherwise.
        */
        public bool CanUndo() => undoStack.Count > 1;

        /*Method Name: CanRedo
        *Purpose: Checks if there is a future state available to redo.
        *Accepts: none
        *Returns: bool – true if redo is possible, false otherwise.
        */
        public bool CanRedo() => redoStack.Count > 0;

        /*Method Name: Undo
        *Purpose: Restores the canvas to the previous state and stores the current one for potential redo.
        *Accepts: List<string> currentState – the current canvas state.
        *Returns: List<string> – the restored previous state.
        */
        public List<string> Undo(List<string> currentState)
        {
            if (CanUndo())
            {
                redoStack.Push(new List<string>(currentState));
                undoStack.Pop(); 
                return new List<string>(undoStack.Peek()); 
            }
            return currentState;
        }

        /*Method Name: Redo
        *Purpose: Reapplies the most recently undone action.
        *Accepts: List<string> currentState – the current canvas state.
        *Returns: List<string> – the redone state.
        */
        public List<string> Redo(List<string> currentState)
        {
            if (CanRedo())
            {
                var redone = redoStack.Pop();
                undoStack.Push(new List<string>(redone));
                return redone;
            }
            return currentState;
        }

        /*Method Name: Initialize
        *Purpose: Resets undo and redo history, starting fresh with the current canvas state.
        *Accepts: List<string> currentState – the initial state of the canvas.
        *Returns: void
        */
        public void Initialize(List<string> currentState)
        {
            undoStack.Clear();
            redoStack.Clear();
            undoStack.Push(new List<string>(currentState));
        }
    }
}
