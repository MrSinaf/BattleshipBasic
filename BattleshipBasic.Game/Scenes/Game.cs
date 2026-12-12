using BattleshipBasic.Components;
using BattleshipBasic.Objects;
using Ratelite;
using Ratelite.GO;
using Ratelite.UI;
using Ratelite.UI.Widgets;

namespace BattleshipBasic.Scenes;

public class Game : Scene
{
	private Canvas canvas = null!;
	private World world = null!;
	
	private Label label = null!;
	private Map map = null!;
	
	public override void Init()
	{
		world = AddPlugin<World>();
		canvas = AddPlugin<Canvas>();
		
		R.game.window.keyPressed += OnKeyPressed;
		R.game.window.mouseButtonPressed += OnMouseButton;
	}
	
	public override void Start()
	{
		canvas.root.AddChild(label = new Label("Hello World")
		{
			pivotAndAnchors = new Vector2(0, 1)
		});
		
		world.AddObject(map = new Map(new Vector2Int(50)));
		world.camera.zoom = 1;
		map.position = new Vector2(0, -12.5F * 16);
		
		components.AddComponent<CameraMovements>();
	}
	
	public override void Update()
	{
		var cursor = world.camera.ScreenToWorldPosition(R.game.window.cursorPosition);
		label.text = $"CURSOR : {cursor}\n" +
					 $"CELL : {map.GetCellPosition(cursor)}\n" +
					 $"Cam : {world.camera.zoomScaled}";
	}
	
	private void OnMouseButton(MouseButton button)
	{
		if (button == MouseButton.Left)
		{
			var cursor = world.camera.ScreenToWorldPosition(R.game.window.cursorPosition);
			map.SetTile(map.GetCellPosition(cursor));
		}
	}
	
	private static void OnKeyPressed(Key key, int _)
	{
		if (key == Key.A)
		{
			Stage.Load(new Game());
		}
	}
	
	public override void Unload()
	{
		R.game.window.keyPressed -= OnKeyPressed;
		R.game.window.mouseButtonPressed -= OnMouseButton;
	}
}