using Godot;
using Godot.Collections;

namespace LobsterHead
{
    [GlobalClass]
    public partial class StoryScene(string sceneName, Json initialDialogue, string sceneBackground, bool isLeftDefault, Variant clueItem, Dictionary<string, Variant> dialogueOptions) : Resource
    {
        [Export]
        public string SceneName { get; set; } = sceneName;
        
        [Export]
        public Json InitialDialogue { get; set; } = initialDialogue;
        
        // [Export]
        // public string SceneBackground { get; set; } = sceneBackground;
        //
        // [Export]
        // public bool IsLeftDefault { get; set; } = isLeftDefault;

        [Export]
        public Variant ClueItem { get; set; } = clueItem;

        [Export]
        public Dictionary<string, Variant> DialogueOptions { get; set; } = dialogueOptions;
        // Var is either null, ClueItem or StoryScene object.

        public StoryScene() : this(null, null, null, true, 0, null) {}
    }
}