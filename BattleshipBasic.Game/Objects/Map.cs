using Ratelite;
using Ratelite.GO;
using Ratelite.Resources;
using Ratelite.Utils;

namespace BattleshipBasic.Objects;

public class Map : RObject
{
	public const byte CELL_SIZE_X = 14;
	public const byte CELL_SIZE_Y = 8;
	public const byte CELL_SIZE_DEPTH = 10;
	
	private readonly Vector2Int size;
	
	public Map(Vector2Int size)
	{
		this.size = size;
		
		var meshes = new (Rect vertices, Region uvs)[size.x * size.y];
		var texture = Vault.GetAsset<Texture2D>("tiles")!;
		var offset = meshes.Length - 1;
		
		for (var x = 0; x < size.x; x++)
		for (var y = 0; y < size.y; y++)
		{
			meshes[offset - (x + y * size.x)] = (
				new Rect(
					new Vector2(
						(x - y) * (CELL_SIZE_X / 2F + 1F) - CELL_SIZE_X / 2F,
						(x + y) * (CELL_SIZE_Y / 2F) - 1
					),
					new Vector2(CELL_SIZE_X, CELL_SIZE_DEPTH)
				), new Region(
					new Vector2(0),
					new Vector2(0.5F, 1)
				));
		}
		mesh = MeshFactory.CreateQuads(meshes);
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
		var isoX = position.x / (CELL_SIZE_X / 2F + 1F);
		var isoY = position.y / (CELL_SIZE_Y / 2F);
		
		var x = (int)MathF.Floor((isoX + isoY) / 2F);
		var y = (int)MathF.Floor((isoY - isoX) / 2F);
		
		if (x < 0 || y < 0 || x >= size.x || y >= size.y)
			return new Vector2Int(-1);
		
		return new Vector2Int(x, y);
	}
}