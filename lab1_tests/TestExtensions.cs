using System;
using System.Reflection;

namespace PeripheryTests
{
    public static class TestExtensions
    {
        public static T GetPrivateField<T>(this object obj, string fieldName)
        {
            var field = obj.GetType().GetField(fieldName,
                BindingFlags.NonPublic |
                BindingFlags.Instance);

            if (field == null)
            {
                var property = obj.GetType().GetProperty(fieldName,
                    BindingFlags.NonPublic |
                    BindingFlags.Instance);

                if (property == null)
                    throw new ArgumentException($"Private field or property '{fieldName}' not found");

                return (T)property.GetValue(obj);
            }

            return (T)field.GetValue(obj);
        }
    }
}