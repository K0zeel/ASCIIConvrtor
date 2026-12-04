using SkiaSharp;
using System.Text;
using System.IO;

namespace ASCIIConv
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string? imagePath = "D:\\ASCII\\ASCIIConv\\ASCIIConv\\e0197c98d915d681a94183fa351ad3d3.jpg";

            if (args.Length > 0)
            {
                imagePath = args[0].Trim('"');
            }
            else
            {

                Console.WriteLine("Введите путь к изображению (или просто нажмите Enter, чтобы взять картинку по умолчанию):");
                string? input = Console.ReadLine()?.Trim('"');

                if (!string.IsNullOrWhiteSpace(input))
                {
                    imagePath = input;
                }
            }

            if (!File.Exists(imagePath))
            {
                Console.WriteLine($"Файл не найден по пути: {imagePath}");
                Console.WriteLine("Нажмите любую клавишу для выхода...");
                Console.ReadKey();
                return;
            }

            int targetWidth = 1024;


            SKBitmap skbitmap = SKBitmap.Decode(imagePath);
            if (skbitmap == null)
            {
                Console.WriteLine("Не удалось загрузить файл");
                return;
            }

            int targetHeight = (int)(skbitmap.Height * ((double)targetWidth / skbitmap.Width) * 0.4);

            SKSamplingOptions sampling = new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.None);
            SKBitmap resbitmap = skbitmap.Resize(new SKImageInfo(targetWidth, targetHeight), sampling);

            if (resbitmap == null)
            {
                Console.WriteLine("Не удалость изменить размер");
                return;
            }

            string asciiArt = ConvertToAscii(resbitmap);

            string outputPath = Path.ChangeExtension(imagePath, ".txt");
            File.WriteAllText(outputPath, asciiArt);

            Console.WriteLine($"ASCII-арт сохранён: {outputPath}");
        }

        static string ConvertToAscii(SKBitmap bitmap)
        {
            string asciiChars = "$@B%8&WM#*oahkbdpqwmZO0QLCJUYXzcvunxrjft/\\|()1{}[]?-_+~<>i!lI;:,\"^`'. ";
            var sb = new StringBuilder();
            for(int y = 0; y < bitmap.Height ; y++)
            {
                for (int x = 0;x < bitmap.Width; x++)
                {
                    SKColor color = bitmap.GetPixel(x, y);
                    double brightness = 0.299 * color.Red + 0.587 * color.Green + 0.114 * color.Blue;
                    int index = (int)(brightness / 255.0 * (asciiChars.Length - 1));
                    sb.Append(asciiChars[index]);
                }
                sb.Append('\n');
            }
            return sb.ToString();
        }
    }
}
