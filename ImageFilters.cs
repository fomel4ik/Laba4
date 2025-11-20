using System;
using Laba4;

public delegate void Filter(Image iamge); //делегат
public static class ImageFilters
{
    public static void ApplyFilter(Image image, Filter filter) //применение фильтра
    {
        filter(image);
    }

    public static void Invert(Image image) //инвертирование цветов
    {
        for (int y = 0; y < image.Height; y++)
        {
            for (int x = 0; x < image.Width; x++)
            {
                Pixel currentPixel = image[x, y];
                image[x, y] = new Pixel
                {
                    R = (byte)(255 - currentPixel.R),
                    G = (byte)(255 - currentPixel.G),
                    B = (byte)(255 - currentPixel.B)
                };
            }
        }
    }

    public static void Grayscale(Image image) //оттенки серого
    {
        for (int y = 0; y < image.Height; y++)
        {
            for (int x = 0; x < image.Width; x++)
            {
                Pixel p = image[x, y];
                byte intensity = (byte)Math.Clamp(
                    Math.Round(0.3 * p.R + 0.59 * p.G + 0.11 * p.B),
                    0, 255);

                image[x, y] = new Pixel
                {
                    R = intensity,
                    G = intensity,
                    B = intensity
                };
            }
        }
    }

    public static void Sepia(Image image) //сепия
    {
        const int T = 20;
        for (int y = 0; y < image.Height; y++)
        {
            for (int x = 0; x < image.Width; x++)
            {
                Pixel p = image[x, y];
                byte intensity = (byte)Math.Clamp(
                    Math.Round(0.3 * p.R + 0.59 * p.G + 0.11 * p.B),
                    0, 255);

                int r = intensity + 2 * T;
                int g = intensity + T;
                int b = intensity;

                image[x, y] = new Pixel
                {
                    R = (byte)Math.Clamp(r, 0, 255),
                    G = (byte)Math.Clamp(g, 0, 255),
                    B = (byte)Math.Clamp(b, 0, 255)
                };
            }
        }
    }


    public static void AdjustBrightness(Image image, int value) //изменение яркости
    {
        for (int y = 0; y < image.Height; y++)
        {
            for (int x = 0; x < image.Width; x++)
            {
                ref Pixel pixelRef = ref image.GetPixel(x, y); // ссылка на пиксель
                AdjustPixelBrightness(ref pixelRef, value);
            }
        }
    }

    private static void AdjustPixelBrightness(ref Pixel p, int value)
    {
        p.R = (byte)Math.Clamp(p.R + value, 0, 255);
        p.G = (byte)Math.Clamp(p.G + value, 0, 255);
        p.B = (byte)Math.Clamp(p.B + value, 0, 255);
    }

}