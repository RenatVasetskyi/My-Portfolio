using System.Threading;
using System.Threading.Tasks;

namespace Architecture.Services.Interfaces
{
    public interface ISceneLoader
    {
        Task Load(string sceneName, CancellationToken cancellationToken);
    }
}
