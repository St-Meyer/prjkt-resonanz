using Godot;
using System;

public partial class StartScreen : Control
{
	private Button _btnNewGame;
	private Button _btnLoadGame;
	private Button _btnOptions;
	private Button _btnExitGame;
	private SaveManager _saveManager;
	private PlayerData _playerData;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_saveManager = GetNode<SaveManager>("/root/SaveManager");
		_playerData = GetNode<PlayerData>("/root/PlayerData");
		_btnNewGame = GetNode<Button>("HBoxContainer/btnNewGame");
		_btnLoadGame = GetNode<Button>("HBoxContainer/btnLoadGame");
		_btnOptions = GetNode<Button>("HBoxContainer/btnOptions");
		_btnExitGame = GetNode<Button>("HBoxContainer/btnExit");

		_btnNewGame.Pressed += HandleNewGamePressed;
		_btnLoadGame.Pressed += HandleLoadGamePressed;
		_btnOptions.Pressed += HandleOptionsPressed;
		_btnExitGame.Pressed += HandleExitPressed;

		// Load Game Button ausgegraut, wenn kein Savefile vorhanden ist
		_btnLoadGame.Disabled = !_saveManager.HasSave(1);
	}

	// Spiel wird beendet
	private void HandleExitPressed()
	{
		GetTree().Quit();
	}

	// Wechsel zu Spieleinstellung-Szene
	private void HandleOptionsPressed()
	{
		GetTree().ChangeSceneToFile("res://PrjktResonanz/scenes/ui/Options.tscn");
	}

	// Aktiver Save wird geladen aus Save 1
	// Wenn Save vorhanden, wechsel auf Test-Level Szene
	// TODO: Auswahl aus 3 Savefiles
	// TODO: Szenenwechsel auf Level mit aktuellen Speicherpunkt
	private void HandleLoadGamePressed()
	{
		_saveManager.ActiveSave = _saveManager.Load(1);
		if (_saveManager.ActiveSave != null)
		{
			GetTree().ChangeSceneToFile("res://PrjktResonanz/scenes/world/test_level.tscn");
		}
	}

	// Neues Spiel wird angefangen mit Wechsel auf Test-Level
	// TODO: Laden auf erstes echtes Level
	private void HandleNewGamePressed()
	{
		_playerData.CurrentHealth = _playerData.MaxHealth;
		_saveManager.ActiveSave = null;
		GetTree().ChangeSceneToFile("res://PrjktResonanz/scenes/world/test_level.tscn");
	}
}
