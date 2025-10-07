using System.Collections.Generic;
using UnityEngine;

namespace Match3.Core
{
	public interface IGameAction { }

	public struct SwapAction : IGameAction
	{
		public readonly Vector2Int from;
		public readonly Vector2Int to;
		public SwapAction(Vector2Int from, Vector2Int to)
		{
			this.from = from;
			this.to = to;
		}
	}

	public struct ClearAction : IGameAction
	{
		public readonly List<Vector2Int> positions;
		public ClearAction(IEnumerable<Vector2Int> positions)
		{
			this.positions = new List<Vector2Int>(positions);
		}
	}

	public struct FallAction : IGameAction
	{
		public readonly Vector2Int to;
		public FallAction(Vector2Int to)
		{
			this.to = to;
		}
	}

	public struct SpawnAction : IGameAction
	{
		public readonly List<Vector2Int> positions;
		public SpawnAction(IEnumerable<Vector2Int> positions)
		{
			this.positions = new List<Vector2Int>(positions);
		}
	}
}


