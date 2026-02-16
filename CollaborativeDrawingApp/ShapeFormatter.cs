/**
 * Class Name: ShapeFormatter
 * Purpose: Provides a utility method to convert raw shape commands into nicely formatted descriptions for output.
 * Coder: Abdul Marouf
 * Date: August 4, 2025
 */

using System;

namespace CollaborativeDrawingApp
{
    public static class ShapeFormatter
    {
        /*Method Name: Format
        *Purpose: Converts a raw shape command string into a formatted, human-readable version (e.g., circle at (x,y) radius r).
        *Accepts: string input – the unformatted shape command.
        *Returns: string – the formatted shape description, or the original input if it's unrecognized.
        */
        public static string Format(string input)
        {
            string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return input;

            string type = parts[0].ToLower();

            return type switch
            {
                "circle" when parts.Length >= 4 => $"circle at ({parts[1]},{parts[2]}) radius {parts[3]}",
                "rectangle" when parts.Length >= 5 => $"rectangle at ({parts[1]},{parts[2]}) {parts[3]}x{parts[4]}",
                "line" when parts.Length >= 5 => $"line from ({parts[1]},{parts[2]}) to ({parts[3]},{parts[4]})",
                _ => input
            };
        }
    }
}
