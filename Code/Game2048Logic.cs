using Sandbox;
using System;
using System.Collections.Generic;
using System.Linq;

public class GameLogic2048
{
	public int[,] Grid { get; private set; } = new int[4, 4];
	public int Score { get; private set; } = 0;
	public bool GameOver { get; private set; } = false;
	public bool Won { get; private set; } = false;

	private Random _random = new Random();

	public GameLogic2048()
	{
		Restart();
	}

	public void Restart()
	{
		Grid = new int[4, 4];
		Score = 0;
		GameOver = false;
		Won = false;
		SpawnTile();
		SpawnTile();
	}

	public void SpawnTile()
	{
		var emptyCells = new List<(int, int)>();
		for ( int r = 0; r < 4; r++ )
		{
			for ( int c = 0; c < 4; c++ )
			{
				if ( Grid[r, c] == 0 ) emptyCells.Add( (r, c) );
			}
		}

		if ( emptyCells.Count > 0 )
		{
			var (r, c) = emptyCells[_random.Next( emptyCells.Count )];
			Grid[r, c] = _random.Next( 10 ) == 0 ? 4 : 2;
		}
	}

	public bool Move( Vector2 direction )
	{
		if ( GameOver ) return false;

		bool moved = false;
		if ( direction.x > 0 ) moved = MoveRight();
		else if ( direction.x < 0 ) moved = MoveLeft();
		else if ( direction.y > 0 ) moved = MoveDown();
		else if ( direction.y < 0 ) moved = MoveUp();

		if ( moved )
		{
			SpawnTile();
			CheckGameState();
		}

		return moved;
	}

	private bool MoveLeft()
	{
		bool moved = false;
		for ( int r = 0; r < 4; r++ )
		{
			var row = GetRow( r );
			var (newRow, rowMoved, scoreGain) = SlideAndMerge( row );
			if ( rowMoved )
			{
				SetRow( r, newRow );
				moved = true;
				Score += scoreGain;
			}
		}
		return moved;
	}

	private bool MoveRight()
	{
		bool moved = false;
		for ( int r = 0; r < 4; r++ )
		{
			var row = GetRow( r ).Reverse().ToArray();
			var (newRow, rowMoved, scoreGain) = SlideAndMerge( row );
			if ( rowMoved )
			{
				SetRow( r, newRow.Reverse().ToArray() );
				moved = true;
				Score += scoreGain;
			}
		}
		return moved;
	}

	private bool MoveUp()
	{
		bool moved = false;
		for ( int c = 0; c < 4; c++ )
		{
			var col = GetColumn( c );
			var (newCol, colMoved, scoreGain) = SlideAndMerge( col );
			if ( colMoved )
			{
				SetColumn( c, newCol );
				moved = true;
				Score += scoreGain;
			}
		}
		return moved;
	}

	private bool MoveDown()
	{
		bool moved = false;
		for ( int c = 0; c < 4; c++ )
		{
			var col = GetColumn( c ).Reverse().ToArray();
			var (newCol, colMoved, scoreGain) = SlideAndMerge( col );
			if ( colMoved )
			{
				SetColumn( c, newCol.Reverse().ToArray() );
				moved = true;
				Score += scoreGain;
			}
		}
		return moved;
	}

	private int[] GetRow( int r ) => new int[] { Grid[r, 0], Grid[r, 1], Grid[r, 2], Grid[r, 3] };
	private void SetRow( int r, int[] values ) { for ( int i = 0; i < 4; i++ ) Grid[r, i] = values[i]; }
	private int[] GetColumn( int c ) => new int[] { Grid[0, c], Grid[1, c], Grid[2, c], Grid[3, c] };
	private void SetColumn( int c, int[] values ) { for ( int i = 0; i < 4; i++ ) Grid[i, c] = values[i]; }

	private (int[], bool, int) SlideAndMerge( int[] line )
	{
		var nonZero = line.Where( x => x != 0 ).ToList();
		var result = new List<int>();
		int scoreGain = 0;
		bool moved = false;

		for ( int i = 0; i < nonZero.Count; i++ )
		{
			if ( i + 1 < nonZero.Count && nonZero[i] == nonZero[i + 1] )
			{
				int newValue = nonZero[i] * 2;
				result.Add( newValue );
				scoreGain += newValue;
				if ( newValue == 2048 ) Won = true;
				i++;
				moved = true;
			}
			else
			{
				result.Add( nonZero[i] );
			}
		}

		while ( result.Count < 4 ) result.Add( 0 );

		var resultArray = result.ToArray();
		if ( !moved )
		{
			for ( int i = 0; i < 4; i++ )
			{
				if ( line[i] != resultArray[i] )
				{
					moved = true;
					break;
				}
			}
		}

		return (resultArray, moved, scoreGain);
	}

	private void CheckGameState()
	{
		// Check for empty cells
		for ( int r = 0; r < 4; r++ )
			for ( int c = 0; c < 4; c++ )
				if ( Grid[r, c] == 0 ) return;

		// Check for possible merges
		for ( int r = 0; r < 4; r++ )
		{
			for ( int c = 0; c < 4; c++ )
			{
				if ( c + 1 < 4 && Grid[r, c] == Grid[r, c + 1] ) return;
				if ( r + 1 < 4 && Grid[r, c] == Grid[r + 1, c] ) return;
			}
		}

		GameOver = true;
	}
}
