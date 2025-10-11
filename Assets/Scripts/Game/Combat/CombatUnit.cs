using DG.Tweening;
using System.Threading.Tasks;
using UnityEngine;

public class CombatUnit : MonoBehaviour
{
    public Transform model; // object chứa animator
    public Animator animator;
    public int attackDelay = 200;
    public Vector3 originalPosition;
    public GameObject attackEffectPrefab;
    private Color originalColor = Color.white;
    public SpriteRenderer spriteRenderer;
    public Stats stats;

    private void Awake()
    {
        originalPosition = transform.position;
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
        originalColor = spriteRenderer.color;
        stats = GetComponent<Stats>();
    }

    public async Task Attack(CombatUnit target)
    {
        await Attack(target, stats.Attack);
    }

    public async Task Attack(CombatUnit target, int damage)
    {
        Vector3 attackPos = Vector3.Lerp(transform.position, target.transform.position, 0.66f);
        await model.DOMove(attackPos, 0.25f)
            .SetEase(Ease.OutQuad)
            .AsyncWaitForCompletion();

        if (animator != null)
            animator.SetTrigger("Attack");

        await Task.Delay(attackDelay);

        target.stats.TakeDamage(damage, stats);

        await target.TakeHit();

        await model.DOMove(originalPosition, 0.25f)
            .SetEase(Ease.InOutQuad)
            .AsyncWaitForCompletion();
    }

    public async Task TakeHit()
    {
        if (spriteRenderer == null) return;

        var seq = DOTween.Sequence();

        seq.Append(model.DOScale(new Vector3(1.1f, 0.85f, 1f), 0.1f));

        seq.Join(spriteRenderer.DOColor(Color.red, 0.1f));

        seq.AppendInterval(0.05f);
        seq.Append(model.DOScale(Vector3.one, 0.1f));
        seq.Join(spriteRenderer.DOColor(originalColor, 0.1f));

        await seq.AsyncWaitForCompletion();
    }
}
