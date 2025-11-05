using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading.Tasks;
namespace ImageProcessingInParallel
{
    class ThumbnailGenerator
    {
        static void Main()
        {
            string inputFolder = @"C:\Images\Input";
            string outputFolder = @"C:\Images\Thumbnails";

            // Ensure output directory exists
            Directory.CreateDirectory(outputFolder);

            // Get all image file paths
            string[] imageFiles = Directory.GetFiles(inputFolder, "*.jpg");

            // Process images in parallel
            Parallel.ForEach(imageFiles, imagePath =>
            {
                try
                {
                    using (var original = Image.FromFile(imagePath))
                    {
                        // Resize to thumbnail (e.g., 100x100)
                        var thumbnail = original.GetThumbnailImage(100, 100, () => false, IntPtr.Zero);

                        // Create output path
                        string fileName = Path.GetFileName(imagePath);
                        string outputPath = Path.Combine(outputFolder, fileName);

                        // Save thumbnail
                        thumbnail.Save(outputPath, ImageFormat.Jpeg);

                        Console.WriteLine($"Processed: {fileName}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing {imagePath}: {ex.Message}");
                }
            });

            Console.WriteLine("Thumbnail generation complete.");
        }
    }
}