using Godot;
using System;
using System.Threading.Tasks;

namespace LobsterHead
{
    public partial class Menu : Control
    {
        #region Signals
        [Signal]
        public delegate void OnStartButtonPressedEventHandler();
        [Signal]
        public delegate void OnExitButtonPressedEventHandler();
        [Signal]
        public delegate void OnVolumeSliderValueChangedEventHandler(double value);
        #endregion

        #region Local Members
        private TextureButton _startButton;
        private TextureButton _exitButton;
        private Slider _volumeSlider;
        private ColorRect _blurShader;
        #endregion

        public bool IsMoving { get; set; } = false;

        // Called when the node enters the scene tree for the first time.
        public override void _Ready()
        {
            if (!Initialize())
            {
                GD.PrintErr("Menu._Ready: Failed to initialize menu buttons.");
            }
        }

        // Called every frame. 'delta' is the elapsed time since the previous frame.
        public override void _Process(double delta)
        {
        }

        private bool Initialize()
        {
            _startButton = GetNode<TextureButton>("HBoxContainer/VBoxContainer/Control2/VBoxContainer/Control/MarginContainer/TextureButton");
            _exitButton = GetNode<TextureButton>("HBoxContainer/VBoxContainer/Control2/VBoxContainer/Control2/MarginContainer/TextureButton");
            _volumeSlider = GetNode<Slider>("HBoxContainer/VBoxContainer2/Control2/HBoxContainer/HSlider");

            _blurShader = GetNode<ColorRect>("ColorRect");

            if (_startButton == null || _exitButton == null || _volumeSlider == null)
            {
                GD.PrintErr("Menu.Initialize: Failed to get required nodes");
                return false;
            }

            _startButton.Pressed += StartButtonPressed;
            _exitButton.Pressed += ExitButtonPressed;
            _volumeSlider.ValueChanged += VolumeSliderValueChanged;

            return true;
        }

        #region Button Callbacks
        private void VolumeSliderValueChanged(double value)
        {
            EmitSignal(SignalName.OnVolumeSliderValueChanged, value);
        }

        private void StartButtonPressed()
        {
            EmitSignal(SignalName.OnStartButtonPressed);
        }

        private void ExitButtonPressed()
        {
            EmitSignal(SignalName.OnExitButtonPressed);
        }
        #endregion

        #region Animation
        public async Task AnimateMenuIn()
        {
            var tween = CreateTween();

        }
        #endregion
    }
}