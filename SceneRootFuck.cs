using Godot;
using System;
using System.Collections.Generic;
using LobsterHead;

public partial class SceneRootFuck : Node
{
    [Export] private DialogueReader _dr;
    [Export] private StoryScene _intro_scene;

    [Export] private SceneBackground _bg;
    [Export] private Texture2D _bg_left;
    [Export] private Texture2D _bg_right;
    [Export] private bool _bg_start_left = true;

    [Export] private Button _pan_left;
    [Export] private Button _pan_right;

    [Export] private Node2D _left_clues;
    [Export] private Node2D _right_clues;

    private List<ClueButton> _left_clue_buttons = new List<ClueButton>();
    private List<ClueButton> _right_clue_buttons = new List<ClueButton>();
    

    public override void _EnterTree()
    {
        _pan_left.Pressed += _PanLeft;
        _pan_right.Pressed += _PanRight;
    }
    
    
    public override void _ExitTree()
    {
        _pan_left.Pressed -= _PanLeft;
        _pan_right.Pressed -= _PanRight;
    }

    public override void _Ready()
    {
        if (_bg_start_left) _PanLeft();
        else _PanRight();
        _left_clues.Visible = false;
        _right_clues.Visible = false;
        
        _TogglePanLeft(false);
        _TogglePanRight(false);
        _dr.DialogueEnded += _IntroDialogueEnded;
        _dr.StartDialogue(_intro_scene.InitialDialogue);

        foreach (Node child in _left_clues.GetChildren())
        {
            if (child is ClueButton) _left_clue_buttons.Add(child as ClueButton);
        }
        foreach (Node child in _right_clues.GetChildren())
        {
            if (child is ClueButton) _right_clue_buttons.Add(child as ClueButton);
        }

        foreach (ClueButton cb in _left_clue_buttons)
        {
            cb.OnPressed += _DoDialogue;
        }
        foreach (ClueButton cb in _right_clue_buttons)
        {
            cb.OnPressed += _DoDialogue;
        }
    }

    private void _IntroDialogueEnded()
    {
        _dr.DialogueEnded -= _IntroDialogueEnded;
        if (_bg_start_left) _PanLeft();
        else _PanRight();
        _TogglePanLeft(!_bg_start_left);
        _TogglePanRight(_bg_start_left);
        
        GD.Print("INTRO DIALOGUE ENEDED");
        GD.Print("SUMMON THE SHRIMP CHILDREN!!!!!!!!");
    }

    private void _DoDialogue(StoryScene scene)
    {
        if (_dr.DialogueOngoing) return;
        GD.Print($"DO DIALOGUE {scene.SceneName}");
        _dr.StartDialogue(scene.InitialDialogue);
    }
    
    

    private void _PanLeft()
    {
        _bg.ChangeBackground(_bg_left);
        _left_clues.Visible = true;
        _right_clues.Visible = false;
        _TogglePanLeft(false);
        _TogglePanRight(true);
    }
    
    private void _PanRight()
    {
        _bg.ChangeBackground(_bg_right);
        _left_clues.Visible = false;
        _right_clues.Visible = true;
        _TogglePanLeft(true);
        _TogglePanRight(false);
    }

    private void _TogglePanLeft(bool buh)
    {
        _pan_left.Disabled = !buh;
    }
    
    private void _TogglePanRight(bool buh)
    {
        _pan_right.Disabled = !buh;
    }
}
