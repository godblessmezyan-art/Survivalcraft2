using Engine.Graphics;

namespace SCIEPort.Features.Architecture
{
    internal static class AzureGlazingTexture
    {
        internal const int Width = 256;

        internal static float U(byte opacity) => (opacity + .5f) / Width;

        internal static byte[] Pixels()
        {
            var pixels = new byte[Width * 4];
            for (int opacity = 0; opacity < Width; opacity++)
            {
                // A neutral, premultiplied texel preserves the vertex tint.
                byte value = (byte)opacity;
                int offset = opacity * 4;
                pixels[offset] = pixels[offset + 1] = pixels[offset + 2] = pixels[offset + 3] = value;
            }
            return pixels;
        }

        internal static Texture2D Create()
        {
            var texture = new Texture2D(Width, 1, 1, ColorFormat.Rgba8888);
            texture.SetData(0, Pixels());
            return texture;
        }
    }
}
