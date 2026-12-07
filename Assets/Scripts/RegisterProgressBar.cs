using UnityEngine;

public class RegisterProgressBar : MonoBehaviour
{
    [SerializeField] private Renderer targetRenderer;
    [Range(0f, 1f)] [SerializeField] private float progress;

    private static readonly int ProgressId = Shader.PropertyToID("_Progress");
    private MaterialPropertyBlock block;

    void Awake() => block = new MaterialPropertyBlock();

    public void SetProgress(float value)
    {
        progress = Mathf.Clamp01(value);
        targetRenderer.GetPropertyBlock(block);
        block.SetFloat(ProgressId, progress);
        targetRenderer.SetPropertyBlock(block);
    }

    void OnValidate()
    {
        if (targetRenderer != null)
        {
            block ??= new MaterialPropertyBlock();
            SetProgress(progress);
        }
    }
}
