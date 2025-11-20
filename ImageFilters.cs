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

    public static void BoxBlur(Image image) //блюр
    {
        int width = image.Width;
        int height = image.Height;

        // создаём копию для чтения исходных данных
        Image src = new Image(image);

        for (int y = 1; y < height - 1; y++)
        {
            for (int x = 1; x < width - 1; x++)
            {
                int sumR = 0, sumG = 0, sumB = 0;

                // собираем 3×3 соседей
                for (int dy = -1; dy <= 1; dy++)
                {
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        ref Pixel p = ref src.GetPixel(x + dx, y + dy);
                        sumR += p.R;
                        sumG += p.G;
                        sumB += p.B;
                    }
                }

                image[x, y] = new Pixel
                {
                    R = (byte)(sumR / 9),
                    G = (byte)(sumG / 9),
                    B = (byte)(sumB / 9)
                };

            }
        }
    }

    public static void MakeContrast(Image image)
    {
        const double factor = 1.5;
        for (int y = 0; y < image.Height; y++)
        {
            for (int x = 0; x < image.Width; x++)
            {
                Pixel p = image[x, y];
                int r = (int)(128 + (p.R - 128) * factor);
                int g = (int)(128 + (p.G - 128) * factor);
                int b = (int)(128 + (p.B - 128) * factor);


                image[x, y] = new Pixel
                {
                    R = (byte)Math.Clamp(r, 0, 255),
                    G = (byte)Math.Clamp(g, 0, 255),
                    B = (byte)Math.Clamp(b, 0, 255)
                };
            }
        }
    }

    public static void AdjustChannels(Image image, sbyte deltaR, sbyte deltaG, sbyte deltaB)
    {
        for (int y = 0; y < image.Height; y++)
        {
            for (int x = 0; x < image.Width; x++)
            {
                Pixel p = image[x, y];
                int newR = p.R + deltaR;
                int newG = p.G + deltaG;
                int newB = p.B + deltaB;
                image[x, y] = new Pixel
                {
                    R = (byte)Math.Clamp(newR, 0, 255),
                    G = (byte)Math.Clamp(newG, 0, 255),
                    B = (byte)Math.Clamp(newB, 0, 255)
                };
            }
        }
    }
}