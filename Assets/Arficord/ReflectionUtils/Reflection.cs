using System;
using System.Collections.Generic;
using System.Linq;

namespace Arf.ReflectionUtils
{
    public static class Reflection
    {
        public static IEnumerable<Type> GetAllInheritedClasses<T>()
        {
            return AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(assembly => assembly.GetTypes())
                .Where(type => type.IsSubclassOf(typeof(T)));
        }
        
        public static IEnumerable<Type> GetAllInheritedClasses(Type parentType)
        {
            return AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(assembly => assembly.GetTypes())
                .Where(type => type.IsSubclassOf(parentType));
        }
        
        public static bool IsGenericList(Type type)
        {
            return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>);
        }
    }
}
