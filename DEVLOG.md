2026-06-07: 
	Ordnerstruktur aufgebaut, 
	Initialen Git-Commit, 
	erstes Movement des Player-Charakters, 
	Coyote Time hinzugefügt,
	Attack Hitbox hinzugefügt mit Angriffs-State Timer,
	TestEnemy mit Gesundheit und verbunden mit Attack Hitbox Signal.
2026-06-08:
	QueueFree() Methode bei Tod des Gegners aufgerufen.
	Bugfix DoubleJump
2026-06-09:
	2D-Kamera an Charakter gebunden
2026-06-10:
	Sprite Flip hinzugefügt
	Attack Hitbox ändert Position bei Richtungswechsel
	.gitignore geändert
	Todesanimation für Gegner hinzugefügt.
2026-06-11:
	Idle Animation für Enemy
	Health Bar für Player
	PlayerData Singleton, um Daten global zu laden
	GameManager, um Spielgeschehen zu verarbeiten
	Mehrere Änderungen zur Optimierung auf vorherige Änderungen
2026-06-12:
	Paralax2D für dynamischen Hintergrund hinzugefügt.
2026-06-13:
	HUD.cs erstellt und mit HealthBar verbunden
	AttackHitbox für Enemy erstellt.
2026-06-17:
	Attack Logik für TestEnemy erstellt.
	Schnelle Bewegung, wenn man Strg gedrückt hält.
2026-06-20:
	Attack Logik mit korrekter Signal Chain erstellt und debugged.
2026-06-22:
	Angfang eines Refactorings für OOP Ansatz
2026-06-23:
	Label für Textdarstellung testweise erstellt,
	für Damage Darstellung des Gegners.
2026-06-24:
	Refactoring der Schadenskette
2026-06-25:
	Refactoring der Schadenskette mit OOP Architektur
2026-06-26:
	Randomized Damage des Players für mehr Varianz, auf Basis der Grundstärke
2026-06-29:
	Box-Muller-Tranform für Normalverteillung des Damages eingebaut.
2026-07-01:
	CritChance Logik eingebaut und mit EmitSignal versendet.
2026-07-03:
	Funktionierende Health Logik des Player und Print, wenn Spieler stirbt.
	Bool in TakeDamage, damit Todes-Signal nur 1x feuer bei Tod.
	Game Over Screen mit Szenenwechsel bei Tod.
	Start Screen mit funktionieren Buttons und spielernder Titelmusik.
2026-07-04:
	Funktionierendes Dialog System
	Projekt wegen Schreibfehler im Ordner refactored.
2026-07-06:
	Funktionierendes Damage Number System.
2026-07-07:
	Bugfix: Funktionierende Healthbar nach Reload
2026-07-08:
	EnemyDataComponent weiter erarbeitet
2026-07-10:
	EnemyDataComponent läuft nun und wird in anderen Components geladen.
	Bugfix: Gegner greift in der Todesanimation noch an.
	Gegner Geschwindigkeit wird aus JSON geladen
2026-07-13:
	HitStop bei Spielerangriffen hinzugefügt, für mehr Impact
2026-07-16:
	SaveData und SaveManager hinzugefügt
2026-07-17:
	Save Methode in SaveManager implementiert, wo Save ID und momentane Leben 
	gespeichert werden.
	Load Methode implementiert.
	Methode implemeitiert, die prüft, ob es schon ein Savefile exisitiert.
2026-07-20:
	EnemyDatabase hinzugefügt, um GetParent() nicht mehr zu nutzen, da fragil.
2026-07-21:
	Savepoint Logic implementiert.
2026-07-23:
	Parameter Namen im SaveManager korrigiert.
	im Game Over Load Button wird jetzt geprüft, ob es einen aktiven Save gibt
	und wird in einer Variable gespeichert. 
2026-07-24:
	Funktionierendes Save System, wo aktuelle Leben und Savepoint ID
	berücksichtigt werden und bei Spielertod beim korrekten Savepoint geladen
	wird.
	Starting Dialogbox wird nur noch aktiviert, wenn es noch keinen aktiven
	Savepoint gibt. 
2026-07-27:
	Cache von DamageNumber wird in _Ready geladen und nicht pro Hit.
	README aktualisiert.
	Erstes Design für Pause Menü erstellt.
2026-08-03:
	Weiter am Pause Menu gearbeitet und Script erstellt.
2026-08-07:
	Funktionierendes Pause Menu mit 3 Buttons und Aufruf über Esc
2026-08-10:
	Infotext über Speicherpunkt, dass man E drücke muss, zum speichern,
	welcher verschwindet, wenn man den Savepont verlässt.
	Gegner jagt Spieler nicht mehr, wenn er in Attackrange ist, um einklemmen
	zu vermeiden.
2026-11-12:
	Bugfix, dass erst die Buttonfunktionen in den Optionen aboniert werden
	und danach eine Settings-Config File gesucht wird.
2026-11-23:
	Lichtwurf des Mondes gefixed.
	CanvasModule, um Dunkelheit der Nacht zu simulieren.
	Score Soundtrack in Test_Level hinzugefügt.
2026-12-09:
	Flying_Test_Enemy hinzugefügt
2026-12-11:
	FlyingTestEnemy random Movement gegeben
	Light mit Ebenen getestet.
2026-12-12:
	Light mit Ebenen weiter getestet.
2026-12-15:
	Bugfixing - CurrentHealth wird beim neuladen eines Spielstandes nicht resettet
	Bugfixing - Neues Spiel setzt activeSave auf null und resettet das Health.
2026-12-16:
	Animation Methode, damit Animationen sich nicht überlagern.
	Flash Animation für erlittenen Schaden beim Gegner.
	FlyingTestEnemy nun AnimatedSprite2D
2026-12-17:
	CameraShake für mehr Impact beim Angriff
