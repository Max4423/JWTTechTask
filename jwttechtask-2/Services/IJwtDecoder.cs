using JwtTechTask.Models;

namespace JwtTechTask.Services
{
    public interface IJwtDecoder
    {
        RootPayload Decode(string jwt);
    }
}