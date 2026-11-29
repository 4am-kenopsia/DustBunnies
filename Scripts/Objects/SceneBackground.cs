using Godot;
using System;
using System.Threading.Tasks;

namespace LobsterHead
{
    public partial class SceneBackground : Control
    {
        public bool IsMoving;

        public Vector2 LeftPosition;
        public Vector2 RightPosition;
        public Vector2 CurrentPosition;
        public Vector2 DefaultPosition { get; set; }

        // Root node for where buttons will be added as children.
        [Export] private Node2D _buttonsRoot;
        [Export] private TextureRect _backgroundTexture;

        // Called when the node enters the scene tree for the first time.
        public override void _Ready()
        {
            Instanitate();
        }

        // Called every frame. 'delta' is the elapsed time since the previous frame.
        public override void _Process(double delta)
        {
        }

        #region Instantiation
        private bool Instanitate()
        {
            // _buttonsRoot = GetNode<Node2D>("BackgroundSprite/ButtonsRoot");
            // _backgroundTexture = GetNode<Sprite2D>("BackgroundSprite");


            if (_buttonsRoot == null || _backgroundTexture == null)
            {
                GD.PrintErr("BackgroundSprite.Instanitate: Failed to instantiate nodes");
                return false;
            }

            return true;
        }
        #endregion

        #region Background Management
        public bool ChangeBackground(Texture2D texture, bool isLeftDefault = true)
        {
            if (texture == null)
            {
                GD.PrintErr("BackgroundSprite.SetBackground: texture is null");
                return false;
            }
            if (texture == _backgroundTexture.Texture)
            {
                GD.PrintErr("BackgroundSprite.SetBackground: texture is the same as the current background");
                return false;
            }
            ClearClueButtons();

            _backgroundTexture.Texture = texture;
            SetPanPositions(Vector2.Zero, new Vector2(texture.GetSize().X / 2 * -1, 0));
            CurrentPosition = isLeftDefault ? LeftPosition : RightPosition;

            return true;
        }
        public bool SetPanPositions(Vector2 leftPosition, Vector2 rightPosition)
        {
            LeftPosition = leftPosition;
            RightPosition = rightPosition;
            return true;
        }
        public async Task PanBackground()
        {
            if (IsMoving)
            {
                GD.PrintErr("BackgroundSprite.PanBackground: background is already moving");
                return;

            }
            IsMoving = true;

            Vector2 targetPosition = CurrentPosition == LeftPosition ? LeftPosition : RightPosition;

            Tween tween = CreateTween();
            tween.TweenProperty(_backgroundTexture, "position", targetPosition, 1.0f)
                .SetTrans(Tween.TransitionType.Linear);
                //.SetEase(Tween.EaseType.InOut);

            await ToSignal(tween, "finished");
            CurrentPosition = targetPosition;
            IsMoving = false;
        }
        #endregion

        #region Button Management
        public bool AddClueButton(Texture2D texture, Vector2 position, Action onPressed)
        {
            if (texture == null)
            {
                GD.PrintErr("BackgroundSprite.AddClueButton: texture is null");
                return false;
            }

            if (position.X >= _backgroundTexture.Texture.GetSize().X || position.Y >= _backgroundTexture.Texture.GetSize().Y)
            {
                GD.PrintErr("BackgroundSprite.AddClueButton: position is out of bounds");
                return false;
            }

            if (onPressed == null)
            {
                GD.PrintErr("BackgroundSprite.AddClueButton: onPressed is null");
                return false;
            }


            ClueButton button = new()
                {
                    Position = position,
                    ButtonTexture = texture,
                    Visible = true
                };
            // button.OnPressed += () => onPressed();

            _buttonsRoot.AddChild(button);

            return true;
        }
        public bool ClearClueButtons()
        {
            foreach (Node child in _buttonsRoot.GetChildren())
            {
                if (child is ClueButton button)
                {
                    _buttonsRoot.RemoveChild(button);
                    button.QueueFree();
                }
            }

            return true;
        }
        public bool RemoveClueButton(ClueButton button)
        {
            if (button == null)
            {
                GD.PrintErr("BackgroundSprite.RemoveClueButton: button is null");
                return false;
            }

            if (!_buttonsRoot.HasNode(button.GetPath()))
            {
                GD.PrintErr("BackgroundSprite.RemoveClueButton: button is not a child of _buttonsRoot");
                return false;
            }

            _buttonsRoot.RemoveChild(button);
            button.QueueFree();

            return true;
        }
        #endregion
    }
}