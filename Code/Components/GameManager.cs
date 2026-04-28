using Sandbox;
using Sandbox.Network;
using System.Linq;

public sealed class GameManager : Component, Component.INetworkListener
{
	[Property] public GameObject PlayerPrefab { get; set; }
	[Property] public GameObject SpawnPoint { get; set; }

	protected override void OnStart()
	{
		if ( !Networking.IsActive )
		{
			Networking.CreateLobby( new LobbyConfig()
			{
				MaxPlayers = 2,
				Privacy = LobbyPrivacy.Public,
				Name = "Chained Together"
			} );
		}
	}

	public void OnActive( Connection connection )
	{
		if ( PlayerPrefab.IsValid() )
		{
			var go = PlayerPrefab.Clone( SpawnPoint.IsValid() ? SpawnPoint.Transform.World : Transform.World );
			go.NetworkSpawn( connection );

			// If it's the second player, create the chain
			if ( Networking.Connections.Count == 2 )
			{
				var players = Scene.GetAllComponents<PlayerMovement>().Select(c => c.GameObject).ToList();
				// Use fallback to CharacterControllers if PlayerMovement aren't present
				if (players.Count < 2)
				{
					players = Scene.GetAllComponents<CharacterController>()
						.Select(c => c.GameObject).ToList();
				}
				// Use fallback to Rigidbodies if CharacterControllers aren't present
				if (players.Count < 2)
				{
					players = Scene.GetAllComponents<Rigidbody>()
						.Where(rb => rb.GameObject.Tags.Has("player"))
						.Select(rb => rb.GameObject).ToList();
				}

				if ( players.Count >= 2 )
				{
					var chainGo = new GameObject(true, "Chain");
					var chain = chainGo.Components.Create<Chain>();
					chain.Player1 = players[0];
					chain.Player2 = players[1];
					chainGo.NetworkSpawn();
				}
			}
		}
	}
}
