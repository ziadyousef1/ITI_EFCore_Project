using System;

namespace ProjectITI.UI
{
    internal class MenuItem
    {
        public string Key { get; }
        public string Text { get; }
        public Action Action { get; }
        public ConsoleColor Color { get; }
        public bool IsHighlighted { get; set; }

        public MenuItem(string key, string text, Action action, ConsoleColor color = ConsoleColor.White)
        {
            Key = key;
            Text = text;
            Action = action;
            Color = color;
            IsHighlighted = false;
        }
        
        public void Display()
        {
            if (IsHighlighted)
            {
                Console.BackgroundColor = ConsoleColor.DarkGray;
                Console.ForegroundColor = ConsoleColor.White;
            }
            else
            {
                Console.BackgroundColor = ConsoleColor.Black;
                Console.ForegroundColor = Color;
            }
            
            Console.Write($" {Key}. ");
            Console.ResetColor();
            
            if (IsHighlighted)
            {
                Console.BackgroundColor = ConsoleColor.DarkGray;
                Console.ForegroundColor = ConsoleColor.White;
            }
            else
            {
                Console.ForegroundColor = Color;
            }
            
            Console.WriteLine($" {Text} ");
            Console.ResetColor();
        }
    }
}
