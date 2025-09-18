using System.Text.Json.Serialization;

namespace Cnml.NServiceBusSample.Messages;

public static class FullNameExtensions
{
    extension(IFullName name)
    {
        [JsonIgnore]
        public string FullName
            => $"{name.FirstName} {name.LastName}";
    }
}
