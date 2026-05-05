using Sandbox;

public sealed class WallManager : Component
{
    [Property] public GameObject WallPrefab { get; set; }
    [Property] public Vector2 MapSize { get; set; } = new Vector2( 20, 20 );

    protected override void OnStart()
    {
        GenerateWalls();
    }

    private void GenerateWalls()
    {
        if ( !WallPrefab.IsValid() ) return;

        float tileSize = 50f;
        int halfWidth = (int)(MapSize.x / 2);
        int halfHeight = (int)(MapSize.y / 2);

        // Top and Bottom walls
        for ( int x = -halfWidth - 1; x <= halfWidth + 1; x++ )
        {
            SpawnWall( x * tileSize, (halfHeight + 1) * tileSize );
            SpawnWall( x * tileSize, -(halfHeight + 1) * tileSize );
        }

        // Left and Right walls
        for ( int y = -halfHeight; y <= halfHeight; y++ )
        {
            SpawnWall( (halfWidth + 1) * tileSize, y * tileSize );
            SpawnWall( -(halfWidth + 1) * tileSize, y * tileSize );
        }
    }

    private void SpawnWall( float x, float y )
    {
        var wall = WallPrefab.Clone();
        wall.Transform.Position = new Vector3( x, y, 0 );
    }
}
