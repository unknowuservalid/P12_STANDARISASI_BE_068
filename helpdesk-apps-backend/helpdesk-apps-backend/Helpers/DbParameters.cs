using System.Collections;
using System.Collections.Concurrent;
using System.Reflection;

namespace helpdesk_apps_backend.Helpers
{
    public sealed class DbParameters : IEnumerable<KeyValuePair<string, object?>>
    {
        private static readonly ConcurrentDictionary<Type, PropertyInfo[]> PropertyCache = new();
        private readonly Dictionary<string, object?> _parameters = new(StringComparer.OrdinalIgnoreCase);

        public DbParameters()
        {
        }

        public DbParameters(object? template)
        {
            if (template != null)
            {
                AddObjectProperties(template);
            }
        }

        public static DbParameters From(object? template) => new(template);

        public DbParameters Add(string name, object? value)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Nama parameter tidak boleh kosong.", nameof(name));
            }

            string cleanName = name.Trim().TrimStart('@', ':');
            _parameters[cleanName] = value;
            return this;
        }

        public DbParameters AddObjectProperties(object template)
        {
            ArgumentNullException.ThrowIfNull(template);

            if (template is IEnumerable<KeyValuePair<string, object?>> keyValuePairs)
            {
                foreach (var kvp in keyValuePairs)
                {
                    Add(kvp.Key, kvp.Value);
                }

                return this;
            }

            var properties = GetCachedProperties(template.GetType());
            foreach (var prop in properties)
            {
                Add(prop.Name, prop.GetValue(template));
            }

            return this;
        }

        internal static PropertyInfo[] GetCachedProperties(Type type)
        {
            return PropertyCache.GetOrAdd(
                type,
                static t => t.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => p.CanRead && p.GetIndexParameters().Length == 0)
                    .ToArray());
        }

        public IEnumerator<KeyValuePair<string, object?>> GetEnumerator() => _parameters.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}