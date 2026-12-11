using UnityEngine;
using UnityEngine.Rendering;
using Unity.Cinemachine;
using System;
using UnityEngine.Rendering.Universal;
public class FXManager : MonoBehaviour
{
    [SerializeField] private Volume vol;
    [SerializeField] private CinemachineBasicMultiChannelPerlin shake;
    public static Action<int, float> activateFX;

    [SerializeField] private float defFxBloom;
    [SerializeField] private float defFxCA;
    [SerializeField] private float defFxVG;
    [SerializeField] private Color defFxColorFilter;
    [SerializeField] private Color FxColorFilter;
    [SerializeField] private float FxColorFilterI;
    [SerializeField] private float returnBackSpeedBloom;
    [SerializeField] private float returnBackSpeedCA;
    [SerializeField] private float returnBackSpeedVG;
    [SerializeField] private float returnBackSpeedCol;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        activateFX += ApplyFX;
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void FixedUpdate()
    {
        UpdateFX();
    }

    private void UpdateFX()
    {
        if (vol.profile.TryGet<Bloom>(out var bloom))
        {
            if(bloom.intensity.value > defFxBloom)
            {
                bloom.intensity.value -= returnBackSpeedBloom;
            }
        }
        if (vol.profile.TryGet<ChromaticAberration>(out var CA))
        {
            if (CA.intensity.value > defFxCA)
            {
                CA.intensity.value -= returnBackSpeedCA;
            }
        }
        if (vol.profile.TryGet<Vignette>(out var VG))
        {
            if (VG.intensity.value > defFxVG)
            {
                VG.intensity.value -= returnBackSpeedVG;
            }
        }
        if (vol.profile.TryGet<ColorAdjustments>(out var col))
        {
            if(FxColorFilterI < 1)
            {
                FxColorFilterI += returnBackSpeedCol;
                col.colorFilter.value = Color.Lerp(FxColorFilter, defFxColorFilter, FxColorFilterI);
            }
        }
    }

    private void ApplyFX(int id, float value)
    {
        if (id == 0)
        {
            if (vol.profile.TryGet<Bloom>(out var bloom))
            {
                bloom.intensity.value = value;
            }
        }
        if (id == 1)
        {
            if (vol.profile.TryGet<ChromaticAberration>(out var CA))
            {
                CA.intensity.value = value;
            }
        }
        if (id == 2)
        {
            if (vol.profile.TryGet<Vignette>(out var VG))
            {
                VG.intensity.value = value;
            }
        }
        if(id == 3)
        {
            if (vol.profile.TryGet<ColorAdjustments>(out var col))
            {
                col.colorFilter.value = FxColorFilter;
                FxColorFilterI = 0;
            }
        }
    }
}
