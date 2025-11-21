using System.Threading.Tasks;

namespace RealEstate.Application.Interfaces
{
    public interface IChatService
    {
        Task<string> GetResponseAsync(string userMessage);
    }
}
