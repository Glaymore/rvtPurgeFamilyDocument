using Autodesk.Revit.UI;
using System;
using System.Threading.Tasks;

namespace rvtPurgeFamilyDocument.Services
{
    public class AsyncExternalEventHandler : IExternalEventHandler
    {
        Func<UIApplication, object> _function;
        TaskCompletionSource<object> _completionSource;

        public void SetFunction(Func<UIApplication, object> function)
        {
            _function = function;
            _completionSource = new TaskCompletionSource<object>();
        }
        public Task<object> AsyncResult()
        {
            return _completionSource.Task;
        }

        public void Execute(UIApplication app)
        {
            try
            {
                var result = _function.Invoke(app);
                _completionSource.TrySetResult(result);
            }
            catch (Exception ex)
            {
                _completionSource.TrySetException(ex);
            }
        }
        public string GetName()
        {
            return Guid.NewGuid().ToString();
        }
    }
}
