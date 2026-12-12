using BattleshipBasic.Scenes;
using Ratelite;
using Ratelite.GO;
using Ratelite.Resources;
using Ratelite.UI;
using Ratelite.UI.Widgets;

namespace BattleshipBasic;

internal abstract class Program
{
	private static void Main(string[] _)
	{
		Stage.loadingScene = new Loading();
		
		var game = R.CreateGame("Battleship Basic")
					.AddModules(typeof(UIModule), typeof(GOModule))
					.LoadingAssets(Loading);
		#if DEBUG
		game.SetStartingScene<Game>();
		#elif RELEASE
		game.SetStartingScene<Splash>();
		#endif
		SetupPrefabs();
		game.Run();
	}
	
	private static async Task Loading(IProgress<float> p)
	{
		p.Report(0);
		await Vault.LoadResourceAsync<BitmapFont>(
			"fonts/tommy.ttf",
			"big",
			new BitmapFont.Config(new Vector2Int(256), 32)
		);
		await Vault.LoadResourceAsync<BitmapFont>(
			"fonts/tommy.ttf",
			"default",
			new BitmapFont.Config(new Vector2Int(256), 18)
		);
		p.Report(0.5F);
		
		await Vault.LoadResourceAsync<Texture2D>("textures/purrvert.png", "purrvert-icon");
		p.Report(0.75F);
		
		await Vault.LoadResourceAsync<Texture2D>("textures/ui.png", "ui");
		await Vault.LoadResourceAsync<Texture2D>("textures/tiles.png", "tiles");
		p.Report(1);
	}
	
	private static void SetupPrefabs()
	{
		UIPrefab.Add<Label>(string.Empty, LabelPrefab);
		UIPrefab.Add<Label>("big", LabelPrefabBig);
		UIPrefab.Add<Button>(string.Empty, ButtonPrefab);
		
		void ButtonPrefab(Button e)
		{
			Button.DefaultPrefrab(e);
			e.label.transform = Transform.Upper;
			e.label.position = new Vector2(0, -2);
		}
		
		void LabelPrefab(Label e)
		{
			var font = Vault.GetAsset<BitmapFont>("default")!;
			e.font = font.data;
			e.material = font.material;
			e.useMeshBoundsSize = false;
		}
		
		void LabelPrefabBig(Label e)
		{
			var font = Vault.GetAsset<BitmapFont>("big")!;
			e.font = font.data;
			e.material = font.material;
			e.useMeshBoundsSize = false;
		}
	}
}