using Engine.Graphics;
using Engine.Media;
using Game;

namespace SCIEPort.Features.Inventory
{
    internal static class BlockTextureAtlas
    {
        internal static Texture2D Load(string asset)
        {
            Texture2D texture = ContentManager.Get<Texture2D>(asset);
            // Native PNG content retains its decoded image but allocates empty GPU levels on reset.
            // Refill the existing object so terrain geometry and inventory batches keep valid references.
            if (texture.MipLevelsCount == 1 && texture.Tag is Image image)
                Display.DeviceReset += () => texture.SetData(0, image.Pixels);
            return texture;
        }
    }
}
