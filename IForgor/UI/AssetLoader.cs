using System.IO;
using System.Linq;
using UnityEngine;

namespace IForgor.UI
{
    internal class AssetLoader
    {
        public Sprite spr_bloq { get; }
        public Sprite spr_slider { get; }
        public Sprite spr_arrow { get; }
        public Sprite spr_dot { get; }
        public Sprite spr_slider_dots { get; }
        public Sprite spr_cut_arrow { get; }
        public Sprite spr_saber_bg { get; }
        public Sprite spr_saber_fg { get; }
#if LEGATO_BEFORE_MULTIPLAYER
        public Sprite PauseBackground { get; }
#endif

        public Material mat_UINoGlow { get; }

        public AssetLoader()
        {
            spr_bloq = LoadSpriteFromResource("IForgor.Resources.bloq.png");
            spr_slider = LoadSpriteFromResource("IForgor.Resources.slider.png");
            spr_arrow = LoadSpriteFromResource("IForgor.Resources.arrow.png");
            spr_dot = LoadSpriteFromResource("IForgor.Resources.dot.png");
            spr_slider_dots = LoadSpriteFromResource("IForgor.Resources.slider_dots.png");
            spr_cut_arrow = LoadSpriteFromResource("IForgor.Resources.cut_arrow.png");
            spr_saber_bg = LoadSpriteFromResource("IForgor.Resources.saber_bg.png");
            spr_saber_fg = LoadSpriteFromResource("IForgor.Resources.saber_fg.png");
#if LEGATO_BEFORE_MULTIPLAYER
            PauseBackground = LoadSpriteFromResource("IForgor.Resources.ui.png");
#endif

            mat_UINoGlow = Resources.FindObjectsOfTypeAll<Material>().FirstOrDefault(material => material.name == "UINoGlow");
        }

        private static Sprite LoadSpriteFromResource(string path)
        {
            var assembly = typeof(AssetLoader).Assembly;
            using Stream stream = assembly.GetManifestResourceStream(path);
            if (stream != null)
            {
                using var data = new MemoryStream();
                stream.CopyTo(data);
                Texture2D tex = new Texture2D(2, 2);
                if (tex.LoadImage(data.ToArray()))
                {
                    Sprite sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0, 0), 100);
                    return sprite;
                }
            }

            return null;
        }
    }
}
