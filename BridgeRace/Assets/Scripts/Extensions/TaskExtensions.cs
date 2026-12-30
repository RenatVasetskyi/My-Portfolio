using System;
using System.Threading.Tasks;
using UnityEngine;

namespace Extensions
{
    public static class TaskExtensions
    {
        /// <summary>
        ///     Starts work that nobody awaits. Cancellation is a normal ending; any other exception reaches the console
        ///     instead of being lost with the task. This is the only async void in the project.
        /// </summary>
        public static async void Forget(this Task task)
        {
            try
            {
                await task;
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }
    }
}
