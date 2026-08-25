using Ratelite;
using Ratelite.GO;
using Ratelite.UI;

namespace BattleshipBasic.Components;

public class CameraMovements : IComponent
{
	public bool enable
	{
		get;
		set
		{
			if (value && Stage.current.TryGetPlugin(out World? world))
			{
				camera = world!.camera;
				Stage.current.TryGetPlugin(out canvas);
				R.game.window.mouseButtonPressed += OnMouseButtonPressed;
				R.game.window.mouseButtonReleased += OnMouseButtonReleased;
				R.game.window.scrolled += OnScrolled;
			}
			else
			{
				field = false;
				R.game.window.cursorMoved -= OnCursorMoved;
				R.game.window.mouseButtonPressed -= OnMouseButtonPressed;
				R.game.window.mouseButtonReleased -= OnMouseButtonReleased;
				R.game.window.scrolled -= OnScrolled;
			}
		}
	}
	
	public float minZoom
	{
		get;
		set
		{
			field = value;
			OnScrolled(Vector2Int.zero);
		}
	} = 1;
	
	public float maxZoom
	{
		get;
		set
		{
			field = value;
			OnScrolled(Vector2Int.zero);
		}
	} = 10;
	
	public Camera? camera { get; private set; }
	private Canvas? canvas;
	
	private void OnCursorMoved(Vector2 delta)
	{
		camera.position = (camera.position - delta / camera.zoom).ToVector2Int();
	}
	
	private void OnMouseButtonReleased(MouseButton button)
	{
		if (button == MouseButton.Right)
		{
			R.game.window.cursorMoved -= OnCursorMoved;
		}
	}
	
	private void OnMouseButtonPressed(MouseButton button)
	{
		if (canvas is { hasElementHovered: true })
			return;
		
		if (camera != null && button == MouseButton.Right)
		{
			R.game.window.cursorMoved += OnCursorMoved;
		}
	}
	
	private void OnScrolled(Vector2Int delta)
	{
		if (canvas is { hasElementHovered: true })
			return;
		
		camera.zoom = float.Clamp(camera.zoom += delta.y, minZoom, maxZoom);
	}
}