using Godot;
using System;

namespace LobsterHead
{
    public partial class ObjectButton : Node2D
    {
        [Signal]
        public delegate void OnPressedEventHandler();

        [Signal]
        public delegate void OnMouseEnteredEventHandler();

        [Export]
        public Texture2D ButtonTexture { get; set; }

        private Sprite2D _buttonSprite;
        private Area2D _buttonArea;
        private CollisionShape2D _buttonCollisionShape;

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
        }
        public override void _ExitTree()
        {
            _buttonArea.InputEvent -= OnClick;
            _buttonArea.MouseEntered -= OnMouseEntered;
        }
        private void OnClick(Node _, InputEvent @event, long __)
        {
            if (Input.IsActionJustPressed("Select"))
            {
                EmitSignal(SignalName.OnPressed);
            }
        }
        private void OnMouseEntered()
        {
            EmitSignal("OnMouseEntered");
        }

        #endregion

        private bool Instatiate()
        {
            _buttonSprite = GetNode<Sprite2D>("ButtonSprite");
            _buttonArea = GetNode<Area2D>("ButtonArea");
            _buttonCollisionShape = GetNode<CollisionShape2D>("ButtonArea/CollisionShape2D");

            if (_buttonSprite == null || _buttonArea == null || _buttonCollisionShape == null)
            {
                GD.PrintErr("ObjectButton.Instatiate: Failed to get required nodes");
                return false;
            }

            _buttonSprite.Texture = ButtonTexture;

            return true;
        }
    }
}
