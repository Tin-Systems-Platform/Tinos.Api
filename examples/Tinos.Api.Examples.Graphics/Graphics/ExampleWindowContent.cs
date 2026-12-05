using Cosmos.Kernel.System.Graphics;
using System;
using System.Collections.Generic;
using System.Text;
using Tinos.Api.Common.Graphics.Widgets;
using Tinos.Api.Common.Graphics.Windows;

namespace Tinos.Api.Examples.Graphics.Graphics
{
    public class ExampleWindowContent : IWindowContent, IWindowKeyInputHandler
    {
        private readonly Label _status = new()
        {
            X = 10,
            Y = 40,
            Text = "Enter your name:"
        };

        private readonly TextBox _nameInput = new()
        {
            X = 10,
            Y = 65,
            Width = 180,
            Height = 30
        };

        private readonly ButtonWidget _button;
        private readonly WidgetContainer _container;

        public ExampleWindowContent()
        {
            _button = new ButtonWidget
            {
                X = 10,
                Y = 110,
                Width = 100,
                Height = 30,
                Text = "Submit",
                OnClick = () => _status.Text = $"Hello, {_nameInput.Text}!"
            };

            _container = new WidgetContainer
            {
                X = 0,
                Y = 30,
                Width = 220,
                Height = 150
            };
            _container.Add(_status);
            _container.Add(_nameInput);
            _container.Add(_button);
        }

        public void DrawContent(Canvas canvas)
        {
            _container.Draw(canvas);
        }

        public void HandleInput(int mouseX, int mouseY, bool leftButtonDown)
        {
            _nameInput.HandleInput(mouseX, mouseY, leftButtonDown);
            _button.HandleInput(mouseX, mouseY, leftButtonDown);
        }

        public void HandleKeyInput(ConsoleKeyInfo keyInfo)
        {
            _nameInput.HandleInput(keyInfo);
        }

        public string WindowTitle(string title) => title;
    }
}
