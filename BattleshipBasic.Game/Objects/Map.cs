using Ratelite;
using Ratelite.GO;
using Ratelite.Resources;
using Ratelite.Utils;

namespace BattleshipBasic.Objects;

public class Map : RObject
{
	private const byte CELL_SIZE_X = 14;
	private const byte CELL_SIZE_Y = 8;
	private const byte CELL_SIZE_DEPTH = 10;
	private const float CELL_STEP_X = CELL_SIZE_X / 2F + 1;
	private const float CELL_STEP_Y = CELL_SIZE_Y / 2F;
	
	public readonly Vector2Int size;
	
	public Map(Vector2Int size)
	{
		this.size = size;
		
		var meshes = new (Rect vertices, Region uvs)[size.x * size.y];
		var texture = Vault.GetAsset<Texture2D>("tiles")!;
		var offset = meshes.Length - 1;
		
		const float deltaCellX = CELL_SIZE_X / 2F;
		const float deltaCellY = CELL_SIZE_Y / 2F - CELL_SIZE_DEPTH;
		for (var x = 0; x < size.x; x++)
		for (var y = 0; y < size.y; y++)
		{
			meshes[offset - (x + y * size.x)] = (
				new Rect(
					new Vector2(
						(x - y) * CELL_STEP_X - deltaCellX,
						(x + y) * CELL_STEP_Y + deltaCellY
					),
					new Vector2(CELL_SIZE_X, CELL_SIZE_DEPTH)
				), new Region(
					new Vector2(0),
					new Vector2(0.5F, 1)
				));
		}
		mesh = MeshFactory.CreateQuads(meshes);
		material = new MaterialObject().SetTexture(texture);
	}
	
	public void SetTile(Vector2Int cellPosition)
	{
		if (cellPosition.x < 0 || cellPosition.y < 0 ||
			cellPosition.x >= size.x || cellPosition.y >= size.y)
			return;
		
		var offset = (size.x * size.y - 1) * 4;
		if (mesh is Mesh<VertexPositionUV> m)
		{
			var vIndex = offset - (cellPosition.x + cellPosition.y * size.x) * 4;
			m.vertices[vIndex].uv = new Vector2(0.5F, 0);
			m.vertices[vIndex + 1].uv = new Vector2(1, 0);
			m.vertices[vIndex + 2].uv = new Vector2(1, 1);
			m.vertices[vIndex + 3].uv = new Vector2(0.5F, 1);
			mesh.ApplyVertex();
		}
	}
	
	public Vector2Int GetCellPosition(Vector2 position)
	{
		var localPosition = position - this.position;
		var isoX = localPosition.x / CELL_STEP_X;
		var isoY = localPosition.y / CELL_STEP_Y;
		var baseX = (int)MathF.Floor((isoX + isoY) / 2F);
		var baseY = (int)MathF.Floor((isoY - isoX) / 2F);
		
		for (var offsetX = -1; offsetX <= 1; offsetX++)
		for (var offsetY = -1; offsetY <= 1; offsetY++)
		{
			var cellX = baseX + offsetX;
			var cellY = baseY + offsetY;
			
			if (cellX < 0 || cellY < 0 || cellX >= size.x || cellY >= size.y)
				continue;
			
			var delta = localPosition - new Vector2(
				(cellX - cellY) * CELL_STEP_X, (cellX + cellY) * CELL_STEP_Y
			);
			
			if (MathF.Abs(delta.x) / CELL_STEP_X + MathF.Abs(delta.y) / CELL_STEP_Y <= 1F)
				return new Vector2Int(cellX, cellY);
		}
		
		return new Vector2Int(-1);
	}
}