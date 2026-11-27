using UnityEngine.Rendering;

namespace Aoyon.UnlitTexturePreview;

internal static class MaterialCull
{
    public static CullMode Get(Material material)
    {
        if (LilToonCull.TryGet(material, out var cull))
        {
            return cull;
        }

        return CullMode.Back;
    }
}
