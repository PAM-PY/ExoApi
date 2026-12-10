using ExoApi.Models;

namespace ExoApi.Security;

public interface ITokenService
{
    string GerarToken(Usuario usuario);
}
