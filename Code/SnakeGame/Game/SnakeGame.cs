using System;
using System.Collections.Generic;
using Sandbox;

public sealed class SnakeGameManager : Component
{
	[Property] public GameObject SnakeHeadPrefab { get; set; }
	[Property] public GameObject SnakeBodyPrefab { get; set; }
	[Property] public GameObject FoodPrefab { get; set; }

	[Property] public float MoveInterval { get; set; } = 0.15f;
	[Property] public Vector2 MapSize { get; set; } = new Vector2( 20, 20 );

	private List<GameObject> snakeBody = new List<GameObject>();
	private Vector2 currentDirection = Vector2.Up;
	private Vector2 nextDirection = Vector2.Up;
	private TimeSince lastMoveTime;
	private GameObject food;

	public int Score { get; private set; }
	public bool IsGameOver { get; private set; }

	protected override void OnStart()
	{
		StartGame();
	}

	public void StartGame()
	{
		// Cleanup existing
		foreach ( var bodyPart in snakeBody )
		{
			if ( bodyPart.IsValid() )
			{
				bodyPart.Destroy();
			}
		}
		snakeBody.Clear();

		if ( food.IsValid() )
		{
			food.Destroy();
		}

		Score = 0;
		IsGameOver = false;
		currentDirection = Vector2.Right; // Start moving visually UP
		nextDirection = Vector2.Right;
		lastMoveTime = 0;

		// Initialize Snake
		if ( SnakeHeadPrefab.IsValid() )
		{
			var head = SnakeHeadPrefab.Clone();
			head.Transform.Position = new Vector3( 0, 0, 0 );
			snakeBody.Add( head );
		}

		SpawnFood();
	}

	protected override void OnUpdate()
	{
		if ( IsGameOver ) return;

		// Input handling - checking Action Inputs and Raw Keys (ZQSD + Arrows)
		// Visually, the camera is pitched 90 degrees down. So:
		// Right (+X) visually moves UP.
		// Left (-X) visually moves DOWN.
		// Forward (+Y) visually moves LEFT.
		// Backward (-Y) visually moves RIGHT.
		// Let Vector2.Right represent +X (Visual Up)
		// Let Vector2.Left represent -X (Visual Down)
		// Let Vector2.Up represent +Y (Visual Left)
		// Let Vector2.Down represent -Y (Visual Right)

		bool isUp = Input.Pressed( "Forward" ) || Input.Keyboard.Pressed("Z") || Input.Keyboard.Pressed("W") || Input.Keyboard.Pressed("UPARROW");
		bool isDown = Input.Pressed( "Backward" ) || Input.Keyboard.Pressed("S") || Input.Keyboard.Pressed("DOWNARROW");
		bool isLeft = Input.Pressed( "Left" ) || Input.Keyboard.Pressed("Q") || Input.Keyboard.Pressed("A") || Input.Keyboard.Pressed("LEFTARROW");
		bool isRight = Input.Pressed( "Right" ) || Input.Keyboard.Pressed("D") || Input.Keyboard.Pressed("RIGHTARROW");

		if ( isUp && currentDirection != Vector2.Left ) nextDirection = Vector2.Right; // Right is Visual Up
		if ( isDown && currentDirection != Vector2.Right ) nextDirection = Vector2.Left; // Left is Visual Down
		if ( isLeft && currentDirection != Vector2.Down ) nextDirection = Vector2.Up; // Up is Visual Left
		if ( isRight && currentDirection != Vector2.Up ) nextDirection = Vector2.Down; // Down is Visual Right

		if ( lastMoveTime >= MoveInterval )
		{
			MoveSnake();
			lastMoveTime = 0;
		}
	}

	private void MoveSnake()
	{
		if ( snakeBody.Count == 0 ) return;

		currentDirection = nextDirection;
		var head = snakeBody[0];
		var currentHeadPos = head.Transform.Position;

		var nextPos = currentHeadPos + new Vector3( currentDirection.x, currentDirection.y, 0 ) * 50f;

		// Check Map Bounds
		if ( Math.Abs( nextPos.x ) > MapSize.x * 25f || Math.Abs( nextPos.y ) > MapSize.y * 25f )
		{
			GameOver();
			return;
		}

		// Check Food
		bool ateFood = false;
		if ( food.IsValid() && Vector3.DistanceBetween( nextPos, food.Transform.Position ) < 10f )
		{
			ateFood = true;
			Score++;
			food.Destroy();
			SpawnFood();
		}

		// Check Self Collision
		// Ignore the very last segment since it will move out of the way, unless we just ate food and grew
		int tailLimit = ateFood ? snakeBody.Count : snakeBody.Count - 1;
		for ( int i = 1; i < tailLimit; i++ )
		{
			if ( Vector3.DistanceBetween( nextPos, snakeBody[i].Transform.Position ) < 10f )
			{
				GameOver();
				return;
			}
		}

		// Move body
		Vector3 prevPos = nextPos;
		for ( int i = 0; i < snakeBody.Count; i++ )
		{
			var tempPos = snakeBody[i].Transform.Position;
			snakeBody[i].Transform.Position = prevPos;
			prevPos = tempPos;
		}

		if ( ateFood && SnakeBodyPrefab.IsValid() )
		{
			var newBody = SnakeBodyPrefab.Clone();
			newBody.Transform.Position = prevPos;
			snakeBody.Add( newBody );
		}
	}

	private void SpawnFood()
	{
		if ( !FoodPrefab.IsValid() ) return;

		int x = Game.Random.Int( -(int)MapSize.x / 2, (int)MapSize.x / 2 );
		int y = Game.Random.Int( -(int)MapSize.y / 2, (int)MapSize.y / 2 );

		food = FoodPrefab.Clone();
		food.Transform.Position = new Vector3( x * 50f, y * 50f, 0 );
	}

	private void GameOver()
	{
		IsGameOver = true;
		Sandbox.Services.Stats.SetValue( "snake_highscore", Score );
	}
}
