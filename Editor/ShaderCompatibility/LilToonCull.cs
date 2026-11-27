using UnityEngine.Rendering;

namespace Aoyon.UnlitTexturePreview;

internal static class LilToonCull
{
    private static readonly int CullProperty = Shader.PropertyToID("_Cull");

    public static bool TryGet(Material material, out CullMode cull)
    {
        if (material.shader.name.Contains("lilToon") && material.HasProperty(CullProperty))
        {
            cull = (CullMode)material.GetFloat(CullProperty);
            return true;
        }

        cull = default;
        return false;
    }
}
