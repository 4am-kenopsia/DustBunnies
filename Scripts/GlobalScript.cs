using Godot;
using System;
using System.Collections.Generic;
using DustBunnies.Scripts;

public partial class GlobalScript : Node
{
	public static GlobalScript Instance { get; private set; }

	public override void _Ready()
	{
		Instance = this;
	}
	
	public int GlobalNumer = 67;

	#region ClueInventory

	public Dictionary<int, ClueItem> ClueList = new Dictionary<int, ClueItem>();

	#endregion
}
