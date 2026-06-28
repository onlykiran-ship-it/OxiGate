using SkiaSharp;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Alprogcitra1.Services
{
    public class FaceRecognitionService : IFaceRecognitionService
    {
        private const int GridSize = 16; // 16x16 grid
        private const int EmbeddingSize = GridSize * GridSize; // 256 dimensions

        public Task<float[]> ExtractEmbeddingAsync(byte[] imageBytes)
        {
            return Task.Run(() =>
            {
                try
                {
                    using var bitmap = SKBitmap.Decode(imageBytes);
                    if (bitmap == null)
                    {
                        throw new InvalidDataException("Failed to decode image bytes.");
                    }

                    var info = new SKImageInfo(GridSize, GridSize);
                    using var resized = bitmap.Resize(info, SKFilterQuality.Medium);
                    if (resized == null)
                    {
                        throw new InvalidOperationException("Failed to resize image.");
                    }

                    float[] embedding = new float[EmbeddingSize];
                    int index = 0;

                    for (int y = 0; y < GridSize; y++)
                    {
                        for (int x = 0; x < GridSize; x++)
                        {
                            var color = resized.GetPixel(x, y);
                            
                            // Grayscale conversion using luminance formula (0.3R + 0.59G + 0.11B)
                            float gray = (0.3f * color.Red + 0.59f * color.Green + 0.11f * color.Blue);
                            
                            // Normalize to [0.0, 1.0]
                            embedding[index++] = gray / 255.0f;
                        }
                    }

                    return embedding;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"FaceRecognitionService Error: {ex.Message}");
                    // Return dummy/empty embedding on failure
                    return new float[EmbeddingSize];
                }
            });
        }

        public double CompareEmbeddings(float[] embedding1, float[] embedding2)
        {
            if (embedding1 == null || embedding2 == null || embedding1.Length != EmbeddingSize || embedding2.Length != EmbeddingSize)
            {
                return 0.0;
            }

            int matchedPixels = 0;
            const float tolerance = 0.20f; // corresponds to ~50 gray level difference (50 / 255 = 0.196)

            for (int i = 0; i < EmbeddingSize; i++)
            {
                float diff = Math.Abs(embedding1[i] - embedding2[i]);
                if (diff < tolerance)
                {
                    matchedPixels++;
                }
            }

            double similarity = ((double)matchedPixels / EmbeddingSize) * 100.0;
            return similarity;
        }
    }
}
