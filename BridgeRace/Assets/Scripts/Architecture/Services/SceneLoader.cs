using System.Threading;
using System.Threading.Tasks;
using Architecture.Services.Interfaces;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Architecture.Services
{
    public class SceneLoader : ISceneLoader
    {
        public async Task Load(string sceneName, CancellationToken cancellationToken)
        {
            await Awaitable.FromAsyncOperation(SceneManager.LoadSceneAsync(sceneName), cancellationToken);
        }
    }
}
