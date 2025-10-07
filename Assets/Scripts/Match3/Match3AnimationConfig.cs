using UnityEngine;

namespace Match3
{
	[CreateAssetMenu(menuName = "Match3/Animation Config", fileName = "Match3AnimationConfig")]
	public class Match3AnimationConfig : ScriptableObject
	{
		[Header("Durations (seconds)")]
		public float swapDuration = 0.18f;
		public float clearDuration = 0.15f;
		public float spawnDuration = 0.20f;
		public float fallBaseDuration = 0.12f;
		public float fallPerCellDuration = 0.04f;
		public float fallMaxDuration = 0.35f;

		[Header("Easing")]
		public DG.Tweening.Ease swapEase = DG.Tweening.Ease.InOutSine;
		public DG.Tweening.Ease clearEase = DG.Tweening.Ease.InSine;
		public DG.Tweening.Ease spawnEase = DG.Tweening.Ease.OutCubic;
		public DG.Tweening.Ease fallEase = DG.Tweening.Ease.InQuad;
	}
}


