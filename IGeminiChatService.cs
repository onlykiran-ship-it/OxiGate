using System.Threading.Tasks;

namespace Alprogcitra1.Services
{
    public interface IGeminiChatService
    {
        Task<string> ChatAsync(string userMessage, string healthContext);
        Task<string> GetGeminiResponse(string userInput);
    }
}
