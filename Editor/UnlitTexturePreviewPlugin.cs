using nadena.dev.ndmf;

[assembly: ExportsPlugin(typeof(Aoyon.UnlitTexturePreview.UnlitTexturePreviewPlugin))]

namespace Aoyon.UnlitTexturePreview;

[RunsOnAllPlatforms]
internal sealed class UnlitTexturePreviewPlugin : Plugin<UnlitTexturePreviewPlugin>
{
    public override string QualifiedName => "aoyon.unlit-texture-preview";
    public override string DisplayName => "Main Texture Preview";

    protected override void Configure()
    {
        InPhase(BuildPhase.PlatformFinish)
            .Run("Main Texture Preview", _ => { })
            .PreviewingWith(new UnlitTexturePreviewFilter());
    }
}
