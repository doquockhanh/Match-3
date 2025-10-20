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
    private Vector3 originalScale;
    private Color originalColor = Color.white;
    public SpriteRenderer spriteRenderer;
    public GameObject buffEffectPrefab;
    public Stats stats;

    private void Awake()
    {
        originalPosition = transform.position;
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
        originalColor = spriteRenderer.color;
        if (model == null)
            model = transform;
        originalScale = model.localScale;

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

        seq.Append(model.DOScale(new Vector3(originalScale.x * 1.1f,  originalScale.y * 0.85f, originalScale.z), 0.1f));

        seq.Join(spriteRenderer.DOColor(Color.red, 0.1f));

        seq.AppendInterval(0.05f);
        seq.Append(model.DOScale(originalScale, 0.1f));
        seq.Join(spriteRenderer.DOColor(originalColor, 0.1f));

        await seq.AsyncWaitForCompletion();
    }

    public async Task Shield(int shield)
    {
        if (animator != null)
            animator.SetTrigger("Buff");

        await PlayBuffEffect(Color.yellow);
        await Task.Delay(200);

        stats.AddShield(shield);
    }

    public async Task PlayBuffEffect(Color buffColor)
    {
        var seq = DOTween.Sequence();

        if (buffEffectPrefab != null)
        {
            var fx = Instantiate(buffEffectPrefab, transform.position, Quaternion.identity);
            fx.transform.SetParent(null);
            Destroy(fx, 2f);
        }

        seq.Join(spriteRenderer.DOColor(buffColor, 0.2f));

        seq.Append(model.DOScale(originalScale * 1.15f, 0.2f).SetEase(Ease.OutBack));
        seq.AppendInterval(0.2f);
        seq.Append(model.DOScale(originalScale, 0.2f).SetEase(Ease.InOutSine));

        seq.Join(spriteRenderer.DOColor(originalColor, 0.4f));

        await seq.AsyncWaitForCompletion();
    }
}
