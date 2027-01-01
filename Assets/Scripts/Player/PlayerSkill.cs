using System.Collections;
using UnityEngine;

/// <summary>
/// 玩家范围脉冲技能原型：对范围内敌人造成一次伤害。
/// 冷却由 PlayerController 统一管理。
/// </summary>
[RequireComponent(typeof(PlayerController))]
public class PlayerSkill : MonoBehaviour
{
    [Header("脉冲技能")]
    [SerializeField] private float radius = 5f;
    [SerializeField] private float damage = 60f;
    [SerializeField] private float visualDuration = 0.35f;
    [SerializeField] private LayerMask targetLayers = ~0;

    private PlayerController controller;
    private bool subscribed;

    private void Awake()
    {
        controller = GetComponent<PlayerController>();
    }

    private void OnEnable()
    {
        Subscribe();
    }

    private void Start()
    {
        Subscribe();
    }

    private void OnDisable()
    {
        if (subscribed && controller != null)
        {
            controller.OnSkillRequested.RemoveListener(Activate);
            subscribed = false;
        }
    }

    private void Subscribe()
    {
        if (subscribed || controller == null)
            return;

        controller.OnSkillRequested.AddListener(Activate);
        subscribed = true;
    }

    private void Activate()
    {
        Collider[] hits = Physics.OverlapSphere(
            transform.position, radius, targetLayers, QueryTriggerInteraction.Ignore);

        foreach (Collider hit in hits)
        {
            EnemyHealth enemy = hit.GetComponentInParent<EnemyHealth>();
            if (enemy != null && !enemy.IsDead)
                enemy.TakeDamage(damage);
        }

        StartCoroutine(ShowPulse());
        Debug.Log("NEON PROTOCOL：脉冲技能已释放。");
    }

    private IEnumerator ShowPulse()
    {
        GameObject pulse = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        pulse.name = "SkillPulseVisual";
        pulse.transform.position = transform.position + Vector3.up * 0.12f;
        pulse.transform.localScale = Vector3.one * 0.25f;

        Collider collider = pulse.GetComponent<Collider>();
        if (collider != null)
            Destroy(collider);

        Renderer renderer = pulse.GetComponent<Renderer>();
        Shader pulseShader = Shader.Find("Universal Render Pipeline/Lit");
        if (pulseShader == null)
            pulseShader = Shader.Find("Standard");
        if (pulseShader == null)
        {
            Destroy(pulse);
            yield break;
        }
        Material material = new Material(pulseShader);
        material.color = new Color(0.05f, 0.8f, 1f, 0.35f);
        material.SetFloat("_Surface", 1f);
        material.SetFloat("_AlphaClip", 0f);
        material.renderQueue = 3000;
        renderer.material = material;

        float elapsed = 0f;
        while (elapsed < visualDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / visualDuration);
            float diameter = Mathf.Lerp(0.25f, radius * 2f, t);
            pulse.transform.localScale = new Vector3(diameter, 0.08f, diameter);
            yield return null;
        }

        Destroy(pulse);
        Destroy(material);
    }
}
