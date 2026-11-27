using System.Collections.Immutable;
using System.Threading.Tasks;
using nadena.dev.ndmf;
using nadena.dev.ndmf.preview;
using UnityEditor.ShortcutManagement;

namespace Aoyon.UnlitTexturePreview;

internal sealed class UnlitTexturePreviewFilter : IRenderFilter
{
    private static readonly TogglablePreviewNode Preview = TogglablePreviewNode.Create(
        () => "Show Main Textures Only", "aoyon.unlit-texture-preview", initialState: false);

    [Shortcut("Unlit Texture Preview/Toggle", KeyCode.R, ShortcutModifiers.Shift)]
    private static void TogglePreview()
    {
        Preview.IsEnabled.Value = !Preview.IsEnabled.Value;
    }

    public bool IsEnabled(ComputeContext context) => context.Observe(Preview.IsEnabled);

    public IEnumerable<TogglablePreviewNode> GetPreviewControlNodes()
    {
        yield return Preview;
    }

    public ImmutableList<RenderGroup> GetTargetGroups(ComputeContext context)
    {
        return context.GetAvatarRoots()
            .SelectMany(root => context.GetComponentsInChildren<Renderer>(root, true))
            .Where(renderer => renderer is MeshRenderer or SkinnedMeshRenderer)
            .Distinct()
            .Select(renderer => RenderGroup.For(renderer))
            .ToImmutableList();
    }

    public Task<IRenderFilterNode> Instantiate(
        RenderGroup group, IEnumerable<(Renderer, Renderer)> proxyPairs, ComputeContext context)
    {
        var (_, proxy) = proxyPairs.Single();
        var previewShader = PreviewShader;
        var replacements = new Dictionary<Material, Material>();
        foreach (var source in proxy.sharedMaterials)
        {
            if (source == null || replacements.ContainsKey(source))
            {
                continue;
            }

            var replacement = new Material(previewShader) { mainTexture = source.mainTexture };
            replacement.SetFloat(CullProperty, (float)MaterialCull.Get(source));
            replacements.Add(source, replacement);
            ObjectRegistry.RegisterReplacedObject(source, replacement);
        }

        return Task.FromResult<IRenderFilterNode>(new PreviewNode(replacements));
    }

    private const string PreviewShaderName = "Hidden/Aoyon/Unlit Texture Preview";
    private static readonly int CullProperty = Shader.PropertyToID("_Cull");
    private Shader? _previewShader;

    private Shader PreviewShader
    {
        get
        {
            if (_previewShader == null)
            {
                _previewShader = Shader.Find(PreviewShaderName);
            }

            return _previewShader;
        }
    }

    private sealed class PreviewNode : IRenderFilterNode
    {
        private readonly Dictionary<Material, Material> _replacements;

        public PreviewNode(Dictionary<Material, Material> replacements)
        {
            _replacements = replacements;
        }

        public RenderAspects WhatChanged => 0;

        public Task<IRenderFilterNode?> Refresh(
            IEnumerable<(Renderer, Renderer)> proxyPairs, ComputeContext context, RenderAspects updatedAspects)
        {
            if ((updatedAspects & (RenderAspects.Material | RenderAspects.Texture)) != 0)
            {
                return Task.FromResult<IRenderFilterNode?>(null);
            }

            return Task.FromResult<IRenderFilterNode?>(this);
        }

        public void OnFrame(Renderer original, Renderer proxy)
        {
            var materials = proxy.sharedMaterials;
            var changed = false;
            for (var i = 0; i < materials.Length; i++)
            {
                var source = materials[i];
                if (source != null && _replacements.TryGetValue(source, out var replacement))
                {
                    materials[i] = replacement;
                    changed = true;
                }
            }

            if (changed)
            {
                proxy.sharedMaterials = materials;
            }
        }

        public void Dispose()
        {
            foreach (var material in _replacements.Values)
            {
                Object.DestroyImmediate(material);
            }
        }
    }
}
