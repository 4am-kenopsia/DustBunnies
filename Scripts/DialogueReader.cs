using Godot;
using Godot.Collections;

namespace LobsterHead;

public partial class DialogueReader : Control
{
	
	[Signal] public delegate void DialogueEndedEventHandler();
	
	[Export] public Json _json;
	
	[ExportGroup("Node References")]
	[Export] public TextureRect _portrait;
	[Export] public Label _nameTag;
	[Export] public Label _speechBox;
	[Export] public Button _nextButton;
	
	private int _dialogueStep = 0;
	public bool DialogueOngoing = false;

	// Data
	private Dictionary<Variant, Variant> _data;
	private Array<Dictionary<Variant, string>> _dialogue;

	#region Enter/ExitTree

	public override void _EnterTree()
	{
		_nextButton.Pressed += _NextButtonPressed;
	}

	public override void _ExitTree()
	{
		_nextButton.Pressed -= _NextButtonPressed;
	}
	
	// Buffer function from action listener because waawaa can't have non-void func in call
	private void _NextButtonPressed()
	{
		_NextDialogue();
	}

	#endregion
	
	public bool StartDialogue(Json json)
	{
		DialogueOngoing = true;
		if (json == null) return false;
		_json = json;
		
		_data = _json.Data.AsGodotDictionary<Variant, Variant>();
		_dialogue = _data["convo"].AsGodotArray<Dictionary<Variant, string>>();

		_dialogueStep = 0;
		_SetDialogue(0);
		
		return true;
	}

	
	private bool _NextDialogue()
	{
		if (!DialogueOngoing) return false;
		if (_dialogueStep < 0) _dialogueStep = 0;

		if (_dialogueStep >= _dialogue.Count - 1)
		{
			DialogueOngoing = false;
			GD.Print($"Dialogue eneded");
			EmitSignalDialogueEnded();
		}
		else
		{
			_dialogueStep++;
			GD.Print($"Progressing to dstep {_dialogueStep}");
			_SetDialogue(_dialogueStep);
		}
		
		return true;
	}

	#region SetDialogue

	private bool _SetDialogue(int index = 0)
	{
		// If doesn't exist
		if (_dialogue[index] == null) return false;

		Dictionary<Variant, string> d = _dialogue[index];
		
		// If is missing vitals
		if (d["speaker"] == null) return false;
		if (d["text"] == null) return false;
		
		// Check if portrait is missing
		Texture2D portrait = _GetPortrait(d["portrait"]);
		
		
		
		// Update UI
		_nameTag.Text = $"{d["speaker"]}";
		_speechBox.Text = $"{d["text"]}";
		if (portrait != null)
		{
			// NTS: Show portrait logic here, like hide if no image and show if yes
			_portrait.Texture = portrait;
		}
		else
		{
			// NTS: Hide portrait logic here, like hide if no image and show if yes
			_portrait.Texture = null;
		}

		return true;
	}
	
	private Texture2D _GetPortrait(string path)
	{
		if (path == null) return null;
		if (!ResourceLoader.Exists(path)) return null;
		Texture2D p = ResourceLoader.Load(path) as Texture2D;
		return p;
	}

	#endregion
	
}