using Autodesk.Revit.UI;
using System;
using System.Threading.Tasks;

namespace rvtPurgeFamilyDocument.Services
{
    public static class ExternalEventManager
    {
        static AsyncExternalEventHandler _handler;
        static ExternalEvent _externalEvent;
        static bool _hasInitialize = false;
        static object _lock = new object();

        public static void Initialize()
        {
            if (_hasInitialize) return;
            _hasInitialize = true;

            _handler = new AsyncExternalEventHandler();
            _externalEvent = ExternalEvent.Create(_handler);
        }
        public static Task<object> Run(Func<UIApplication, object> function)
        {
            lock (_lock)
            {
                _handler.SetFunction(function);
                _externalEvent.Raise();
                return _handler.AsyncResult();
            }
        }
    }
}
