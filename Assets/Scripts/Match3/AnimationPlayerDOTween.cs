using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using DG.Tweening;

namespace Match3
{
	public class AnimationPlayerDOTween
	{
		private readonly BoardController boardView;
		private readonly Match3AnimationConfig config;

		public AnimationPlayerDOTween(BoardController boardView, Match3AnimationConfig config)
		{
			this.boardView = boardView;
			this.config = config;
		}

		public async Task PlayBatchAsync(IReadOnlyList<Match3.Core.IGameAction> batch)
		{
			var seq = DOTween.Sequence();
			foreach (var action in batch)
			{
				if (action is Match3.Core.SwapAction swap)
				{
					seq.Join(PlaySwap(swap));
				}
				else if (action is Match3.Core.ClearAction clear)
				{
					seq.Join(PlayClear(clear));
				}
				else if (action is Match3.Core.FallAction fall)
				{
					seq.Join(PlayFall(fall));
				}
				else if (action is Match3.Core.SpawnAction spawn)
				{
					seq.Join(PlaySpawn(spawn));
				}
			}
			await seq.AsyncWaitForCompletion();
		}

		Tween PlaySwap(Match3.Core.SwapAction act)
		{
			var dict = boardView.GetTileObjects();
			if (!dict.ContainsKey(act.from) || !dict.ContainsKey(act.to)) return DOTween.Sequence();
			var goA = dict[act.from];
			var goB = dict[act.to];
			var posA = boardView.GetLocalPosition(act.from);
			var posB = boardView.GetLocalPosition(act.to);
			var s = DOTween.Sequence();
			s.Join(goA.transform.DOLocalMove(posB, config.swapDuration).SetEase(config.swapEase));
			s.Join(goB.transform.DOLocalMove(posA, config.swapDuration).SetEase(config.swapEase));
			return s;
		}

		Tween PlayClear(Match3.Core.ClearAction act)
		{
			var s = DOTween.Sequence();
			var dict = boardView.GetTileObjects();
			foreach (var pos in act.positions)
			{
				if (!dict.ContainsKey(pos)) continue;
				var go = dict[pos];
				if (go == null) continue;
				var sr = go.GetComponent<SpriteRenderer>();
				var one = DOTween.Sequence();
				one.Join(go.transform.DOScale(0.2f, config.clearDuration).SetEase(config.clearEase));
				if (sr != null) one.Join(sr.DOFade(0f, config.clearDuration).SetEase(config.clearEase));
				one.OnComplete(() =>
				{
					go.transform.localScale = Vector3.one * boardView.tileSize;
					if (sr != null) sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 1f);
					go.SetActive(false);
				});
				s.Join(one);
			}
			return s;
		}

		Tween PlayFall(Match3.Core.FallAction act)
		{
			var dict = boardView.GetTileObjects();
			if (!dict.ContainsKey(act.to)) return DOTween.Sequence();
			var go = dict[act.to];
			var target = boardView.GetLocalPosition(act.to);
			float step = boardView.tileSize + boardView.spacing;
			go.transform.localPosition = target + Vector3.up * step; // simple 1-cell fall visual
			float duration = Mathf.Clamp(config.fallBaseDuration + config.fallPerCellDuration * 1f, 0f, config.fallMaxDuration);
			return go.transform.DOLocalMove(target, duration).SetEase(config.fallEase);
		}

		Tween PlaySpawn(Match3.Core.SpawnAction act)
		{
			var s = DOTween.Sequence();
			var dict = boardView.GetTileObjects();
			float step = boardView.tileSize + boardView.spacing;
			foreach (var pos in act.positions)
			{
				if (!dict.ContainsKey(pos)) continue;
				var go = dict[pos];
				var target = boardView.GetLocalPosition(pos);
				go.SetActive(true);
				go.transform.localPosition = target + Vector3.up * (step * 1.5f);
				s.Join(go.transform.DOLocalMove(target, config.spawnDuration).SetEase(config.spawnEase));
			}
			return s;
		}
	}
}


