using nadena.dev.ndmf;

[assembly: ExportsPlugin(typeof(Aoyon.MainTexturePreview.MainTexturePreviewPlugin))]

namespace Aoyon.MainTexturePreview;

[RunsOnAllPlatforms]
internal sealed class MainTexturePreviewPlugin : Plugin<MainTexturePreviewPlugin>
{
    public override string QualifiedName => "aoyon.main-texture-preview";
    public override string DisplayName => "Main Texture Preview";

    protected override void Configure()
    {
        InPhase(BuildPhase.PlatformFinish)
            .Run("Main Texture Preview", _ => { })
            .PreviewingWith(new MainTexturePreviewFilter());
    }
}
