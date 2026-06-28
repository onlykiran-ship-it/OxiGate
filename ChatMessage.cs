using System;
using Microsoft.Maui.Controls;

namespace Alprogcitra1.Models
{
    public class ChatMessage
    {
        public string Sender { get; set; } = string.Empty; // "User" or "AI"
        public string Text { get; set; } = string.Empty;
        
        public Color BubbleColor => Sender == "User" ? Color.FromArgb("#5A3FFF") : Color.FromArgb("#E2E8F0");
        public Color TextColor => Sender == "User" ? Colors.White : Color.FromArgb("#1E1E24");
        public LayoutOptions Alignment => Sender == "User" ? LayoutOptions.End : LayoutOptions.Start;
    }
}
