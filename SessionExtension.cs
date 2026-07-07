using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace MyfirstWebApp.Extensions
{
    public static class SessionExtensions
    {
        // Encodes any object layout context cleanly into a JSON string matrix for Session storage
        public static void SetObjectAsJson(this ISession session, string key, object value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        // Decodes the stored JSON string back into a structural C# Object
        public static T? GetObjectFromJson<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default : JsonSerializer.Deserialize<T>(value);
        }
    }
}