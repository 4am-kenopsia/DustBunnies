using Godot;
using System;

namespace LobsterHead
{
    public partial class BackgroundSprite : Sprite2D
    {
        // Root node for where buttons will be added as children.
        private Node2D _buttonsRoot;
        public bool IsMoving;

        // Called when the node enters the scene tree for the first time.
        public override void _Ready()
        {
            InstanitateNodes();
        }

        // Called every frame. 'delta' is the elapsed time since the previous frame.
        public override void _Process(double delta)
        {
        }

        private bool InstanitateNodes()
        {
            _buttonsRoot = GetNode<Node2D>("ButtonsRoot");

            return _buttonsRoot != null;
        }
        public bool SetBackground(Texture2D texture)
        {
            if (texture == null)
            {
                return false;
            }
            Texture = texture;
            return true;
        }

        public bool AddButton(Texture2D texture, Vector2 position, Action onPressed, Action onHover)
        {
            if (texture == null)
            {
                GD.PrintErr("BackgroundSprite.AddButton: texture is null");
                return false;
            }

            if (position.X >= Texture.GetSize().X || position.Y >= Texture.GetSize().Y)
            {
                GD.PrintErr("BackgroundSprite.AddButton: position is out of bounds");
                return false;
            }

            if (onPressed == null)
            {
                GD.PrintErr("BackgroundSprite.AddButton: onPressed is null");
                return false;
            }


            ObjectButton button = new()
                {
                    Position = position,
                    ButtonTexture = texture
                };
            button.OnPressed += () => onPressed();
            button.OnMouseEntered += () => onHover();

            _buttonsRoot.AddChild(button);

            return true;
        }
    }
}