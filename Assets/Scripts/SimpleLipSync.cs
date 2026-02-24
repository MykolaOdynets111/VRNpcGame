using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Tiny placeholder for lip sync: drives a "JawOpen" blendshape if present.
/// Use Rhubarb LipSync to parse a phoneme timeline and convert to mouth openness.
/// </summary>
[RequireComponent(typeof(SkinnedMeshRenderer))]
public class SimpleLipSync : MonoBehaviour
{
    public int jawOpenBlendshapeIndex = 0;
    public float amplitude = 100f; // 0..100 blendshape weight
    public float speed = 8f;

    private SkinnedMeshRenderer _smr;
    private float _target;

    void Awake()
    {
        _smr = GetComponent<SkinnedMeshRenderer>();
    }

    // Call this from your TTS playback (e.g., set loudness 0..1)
    public void SetMouthOpen(float loudness01)
    {
        _target = Mathf.Clamp01(loudness01) * amplitude;
    }

    void Update()
    {
        float current = _smr.GetBlendShapeWeight(jawOpenBlendshapeIndex);
        float next = Mathf.Lerp(current, _target, Time.deltaTime * speed);
        _smr.SetBlendShapeWeight(jawOpenBlendshapeIndex, next);
    }
}
