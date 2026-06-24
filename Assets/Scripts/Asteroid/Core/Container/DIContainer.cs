using System;
using System.Collections.Generic;
using PT.Tools.Debugging;
using UnityEngine;

namespace Asteroid.Core.Container
{
    public class DIContainer
    {
        private readonly Dictionary<Type, object> _services = new();

        public void Register<T>(T service)
        {
            _services[typeof(T)] = service;
        }

        public T Resolve<T>()
        {
            var result = (T)_services[typeof(T)];

            if (result == null)
            {
                DebugManager.Log(DebugCategory.Errors, $"Service of type {typeof(T)} not found", LogType.Error);
            }
            
            return result;
        }
    }
}