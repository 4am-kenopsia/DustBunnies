using Godot;
using System;

namespace LobsterHead
{
    public partial class Ui : Control
    {
        #region Signals
        [Signal]
        public delegate void OnPanButtonPressedEventHandler();
        [Signal]
        public delegate void OnInventoryButtonPressedEventHandler();
        [Signal]
        public delegate void OnPawsButtonPressedEventHandler();
        #endregion

        #region Local Members
        private TextureButton _panButton;
        private TextureButton _inventoryButton;
        private TextureButton _pawsButton;
        #endregion

        // Called when the node enters the scene tree for the first time.
        public override void _Ready()
        {
            if (!Instatiate())
            {
                GD.PrintErr("UI._Ready: Failed to initialize UI buttons.");
            }
        }

        // Called every frame. 'delta' is the elapsed time since the previous frame.
        public override void _Process(double delta)
        {
        }

        #region Initialization
        private bool Instatiate()
        {
            _panButton = GetNode<TextureButton>("VBoxContainer/HBoxContainer2/Control2/PanButton");
            _inventoryButton = GetNode<TextureButton>("VBoxContainer/HBoxContainer2/Control/InventoryButton");
            _pawsButton = GetNode<TextureButton>("VBoxContainer/HBoxContainer/Control/PawsButton");

            if (_panButton == null || _inventoryButton == null || _pawsButton == null)
            {
                GD.PrintErr("UI.Instatiate: Failed to get required nodes");
                return false;
            }

            _panButton.Pressed += PanButtonPressed;
            _inventoryButton.Pressed += InventoryButtonPressed;
            _pawsButton.Pressed += PawsButtonPressed;

            return true;
        }
        #endregion


        #region Button Callbacks
        private void PanButtonPressed()
        {
            GD.Print("Pan button pressed");
            EmitSignal(SignalName.OnPanButtonPressed);
        }

        private void InventoryButtonPressed()
        {
            GD.Print("Inventory button pressed");
            EmitSignal(SignalName.OnInventoryButtonPressed);
        }

        private void PawsButtonPressed()
        {
            GD.Print("Paws button pressed");
            EmitSignal(SignalName.OnPawsButtonPressed);
        }
        #endregion

        public void ToggleVisibility()
        {
            Visible = !Visible;
        }
    }
}