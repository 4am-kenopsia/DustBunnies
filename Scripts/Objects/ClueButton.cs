using Godot;
using System;

namespace LobsterHead
{
    public partial class ClueButton : Node2D
    {
        [Signal]
        public delegate void OnPressedEventHandler(StoryScene scene);

        [Export]
        public Texture2D ButtonTexture { get; set; }

        [Export] public StoryScene LinkedScene;

        #region Local Members
        [Export] private Sprite2D _buttonSprite;
        [Export] private Area2D _buttonArea;
        [Export] private CollisionShape2D _buttonCollisionShape;
        #endregion

        // Called when the node enters the scene tree for the first time.
        public override void _Ready()
        {
            Instatiate();
        }

        // Called every frame. 'delta' is the elapsed time since the previous frame.
        public override void _Process(double delta)
        {
        }

        #region Input Handling
        public override void _EnterTree()
        {
            _buttonArea.InputEvent += OnClick;
            _buttonArea.MouseEntered += OnMouseEntered;
            _buttonArea.MouseExited += OnMouseExited;
        }
        public override void _ExitTree()
        {
            _buttonArea.InputEvent -= OnClick;
            _buttonArea.MouseEntered -= OnMouseEntered;
            _buttonArea.MouseExited -= OnMouseExited;
        }
        private void OnClick(Node _, InputEvent @event, long __)
        {
            if (Input.IsActionJustPressed("Select"))
            {
                GD.Print("beep");
                EmitSignalOnPressed(LinkedScene);
            }
        }
        private void OnMouseEntered()
        {
            // Do nothing for now.
        }
        private void OnMouseExited()
        {
            // Do nothing for now.
        }
        #endregion

        #region Instantiation
        private bool Instatiate()
        {
            // _buttonSprite = GetNode<Sprite2D>("ButtonSprite");
            // _buttonArea = GetNode<Area2D>("ButtonArea");
            // _buttonCollisionShape = GetNode<CollisionShape2D>("ButtonArea/CollisionShape2D");

            if (_buttonSprite == null || _buttonArea == null || _buttonCollisionShape == null)
            {
                GD.PrintErr("ObjectButton.Instatiate: Failed to get required nodes");
                return false;
            }

            _buttonSprite.Texture = ButtonTexture;

            _buttonCollisionShape.Shape = new RectangleShape2D
            {
                Size = new Vector2(ButtonTexture.GetSize().X, ButtonTexture.GetSize().Y)
            };

            _buttonCollisionShape.Position = _buttonSprite.Position;

            return true;
        }
        #endregion
    }
}
