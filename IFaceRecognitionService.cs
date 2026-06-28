using System.IO;
using System.Threading.Tasks;

namespace Alprogcitra1.Services
{
    public interface IFaceRecognitionService
    {
        Task<float[]> ExtractEmbeddingAsync(byte[] imageBytes);
        double CompareEmbeddings(float[] embedding1, float[] embedding2);
    }
}
