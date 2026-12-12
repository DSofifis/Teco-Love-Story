using System;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

public class ControladorParticulas : MonoBehaviour
{
    [Serializable]
    public struct SpriteSet
    {
        public string nombreParticulas;
        public List<Sprite> spritesParticulas;
    }

    [SerializeField] private ParticleSystem targetParticles;
    [SerializeField] private bool stopExistingBeforeTrigger = true;

    [Header("Sets de sprites")]
    [SerializeField] private List<SpriteSet> spritePresets = new List<SpriteSet>();

    private readonly Dictionary<string, List<Sprite>> _presetLookup =
        new Dictionary<string, List<Sprite>>(StringComparer.OrdinalIgnoreCase);

    private void Awake()
    {
        if (targetParticles == null)
        {
            targetParticles = GetComponent<ParticleSystem>();
        }

        ConstruirLookup();
    }

    private void ConstruirLookup()
    {
        _presetLookup.Clear();

        foreach (var preset in spritePresets)
        {
            if (string.IsNullOrWhiteSpace(preset.nombreParticulas)) continue;

            string key = preset.nombreParticulas.Trim();
            _presetLookup[key] = preset.spritesParticulas;
        }
    }

    // Uso en Yarn: <<particulasEmitir NombreObjeto>>
    [YarnCommand("particulasEmitir")]
    public void Emitir()
    {
        if (targetParticles == null) return;

        if (stopExistingBeforeTrigger)
        {
            targetParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        targetParticles.Play();
    }

    /// <summary>
    /// Uso en Yarn: <<setParticulas NombreObjeto preset_nombre>>
    /// </summary>
    [YarnCommand("setParticulas")]
    public void ApplySpritePreset(string presetName)
    {
        if (string.IsNullOrWhiteSpace(presetName)) return;

        string key = presetName.Trim();
        if (!_presetLookup.TryGetValue(key, out var newSprites))
        {
            Debug.LogWarning($"[{nameof(ControladorParticulas)}] No se encontró el set de sprites '{key}' en {name}.", this);
            return;
        }

        SetSprites(newSprites);
    }

    /// <summary>
    /// Reemplaza en código los sprites activos del Texture Sheet Animation module.
    /// </summary>
    public void SetSprites(IList<Sprite> newSprites)
    {
        if (targetParticles == null || newSprites == null) return;

        var tsa = targetParticles.textureSheetAnimation;
        tsa.enabled = true;
        tsa.mode = ParticleSystemAnimationMode.Sprites;

        while (tsa.spriteCount > 0)
        {
            tsa.RemoveSprite(0);
        }

        for (int i = 0; i < newSprites.Count; i++)
        {
            if (newSprites[i] != null)
            {
                tsa.AddSprite(newSprites[i]);
            }
        }
    }
}