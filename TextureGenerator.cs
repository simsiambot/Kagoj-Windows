using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Papery
{
    public class TextureConfig
    {
        public double GrainIntensity { get; set; } = 0.5;
        public double ContrastCompensation { get; set; } = 0.5;
        public double NightSight { get; set; } = 0.0;
        public System.Windows.Media.Color BaseTint { get; set; } = System.Windows.Media.Color.FromRgb(248, 241, 228);
        public System.Windows.Media.Color GrainColor { get; set; } = System.Windows.Media.Color.FromRgb(0, 0, 128);
    }

    public static class TextureGenerator
    {
        private const int WIDTH = 512;
        private const int HEIGHT = 512;
        private static readonly float[] _cachedNoise;
        private static readonly float[] _cachedTooth;
        
        // Warm Amber Color for Night Sight
        private const float NightSightR = 255f;
        private const float NightSightG = 176f;
        private const float NightSightB = 0f;

        public static BitmapSource GeneratePaperTexture(TextureConfig config)
        {
            byte[] pixels = new byte[WIDTH * HEIGHT * 4];

            double darkFactor = 1.0 - (config.ContrastCompensation * 0.5);

            float baseR = (float)(config.BaseTint.R * darkFactor);
            float baseG = (float)(config.BaseTint.G * darkFactor);
            float baseB = (float)(config.BaseTint.B * darkFactor);

            float grainR = config.GrainColor.R;
            float grainG = config.GrainColor.G;
            float grainB = config.GrainColor.B;

            float pulpStrength = 0.02f;
            // Doubled maximum grain intensity by changing multiplier from 0.15f * 2.0 to 0.30f * 2.0 (effectively 4.0x base)
            float grainStrength = 0.30f * (float)(config.GrainIntensity * 2.0); 
            float nightSightFactor = (float)config.NightSight;

            for (int i = 0; i < _cachedNoise.Length; i++)
            {
                float noiseVal = _cachedNoise[i];
                float tooth = _cachedTooth[i]; 

                float pMod = 1.0f + (noiseVal * pulpStrength);
                float curR = baseR * pMod;
                float curG = baseG * pMod;
                float curB = baseB * pMod;

                // Apply Night Sight Blending (Overlay blend towards warm amber)
                if (nightSightFactor > 0)
                {
                    curR += (NightSightR - curR) * nightSightFactor;
                    curG += (NightSightG - curG) * nightSightFactor;
                    curB += (NightSightB - curB) * nightSightFactor;
                }

                if (tooth < 0)
                {
                    float factor = -tooth * grainStrength;
                    curR += (grainR - curR) * factor;
                    curG += (grainG - curG) * factor;
                    curB += (grainB - curB) * factor;
                }
                else
                {
                    float factor = tooth * grainStrength;
                    curR += (255f - curR) * factor;
                    curG += (255f - curG) * factor;
                    curB += (255f - curB) * factor;
                }
                
                byte r = (byte)Math.Clamp(curR, 0, 255);
                byte g = (byte)Math.Clamp(curG, 0, 255);
                byte b = (byte)Math.Clamp(curB, 0, 255);
                
                int px = i * 4;
                pixels[px] = b;
                pixels[px + 1] = g;
                pixels[px + 2] = r;
                pixels[px + 3] = 255;
            }

            return BitmapSource.Create(WIDTH, HEIGHT, 96, 96, PixelFormats.Bgra32, null, pixels, WIDTH * 4);
        }

        private static float Noise(float x, float y)
        {
            int X = (int)Math.Floor(x) & 255;
            int Y = (int)Math.Floor(y) & 255;
            x -= (float)Math.Floor(x);
            y -= (float)Math.Floor(y);
            float u = Fade(x);
            float v = Fade(y);
            int A = p[X] + Y, AA = p[A], AB = p[A + 1],
                B = p[X + 1] + Y, BA = p[B], BB = p[B + 1];
            return Lerp(v, Lerp(u, Grad(p[AA], x, y),
                                   Grad(p[BA], x - 1, y)),
                           Lerp(u, Grad(p[AB], x, y - 1),
                                   Grad(p[BB], x - 1, y - 1)));
        }

        private static float Fade(float t) => t * t * t * (t * (t * 6 - 15) + 10);
        private static float Lerp(float t, float a, float b) => a + t * (b - a);
        private static float Grad(int hash, float x, float y)
        {
            int h = hash & 15;
            float u = h < 8 ? x : y,
                  v = h < 4 ? y : h == 12 || h == 14 ? x : 0.0f;
            return ((h & 1) == 0 ? u : -u) + ((h & 2) == 0 ? v : -v);
        }

        private static readonly int[] p = new int[512];
        static TextureGenerator()
        {
            var permutation = new int[256];
            var random = new Random(42);
            for (int i = 0; i < 256; i++) permutation[i] = i;
            for (int i = 0; i < 256; i++)
            {
                int j = random.Next(256);
                (permutation[i], permutation[j]) = (permutation[j], permutation[i]);
                p[i] = p[i + 256] = permutation[i];
            }

            _cachedNoise = new float[WIDTH * HEIGHT];
            _cachedTooth = new float[WIDTH * HEIGHT];

            for (int y = 0; y < HEIGHT; y++)
            {
                for (int x = 0; x < WIDTH; x++)
                {
                    int i = y * WIDTH + x;
                    
                    float nx = (float)x / 100f;
                    float ny = (float)y / 100f;
                    _cachedNoise[i] = Noise(nx, ny);
                    
                    // Gaussian tooth for better texture
                    double u1 = 1.0 - random.NextDouble();
                    double u2 = 1.0 - random.NextDouble();
                    double randStdNormal = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Sin(2.0 * Math.PI * u2);
                    _cachedTooth[i] = (float)Math.Clamp(randStdNormal * 0.5, -1.0, 1.0);
                }
            }
        }
    }
}
