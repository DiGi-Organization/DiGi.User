using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.User.Classes
{
    /// <summary>
    /// The API key of an AI model connected by a user (<see cref="UserModel"/>), encrypted by the web server.
    /// <para>Only the web server holds the secret that opens it. The user service stores and returns these values without being able to read the key. The key is bound to its account, connection and service, so it does not open in another row.</para>
    /// </summary>
    public class UserModelKey : Core.Classes.SerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Encrypted))]
        private readonly string? encrypted;

        [JsonInclude, JsonPropertyName(nameof(Nonce))]
        private readonly string? nonce;

        [JsonInclude, JsonPropertyName(nameof(Version))]
        private readonly int version;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserModelKey"/> class.
        /// </summary>
        /// <param name="encrypted">The AES-256-GCM ciphertext followed by its 16-byte tag, as Base64.</param>
        /// <param name="nonce">The 12-byte nonce of the encryption, as Base64.</param>
        /// <param name="version">The number of the web server's secret the key was encrypted with.</param>
        public UserModelKey(string? encrypted, string? nonce, int version)
            : base()
        {
            this.encrypted = encrypted;
            this.nonce = nonce;
            this.version = version;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserModelKey"/> class as a copy of another instance.
        /// </summary>
        /// <param name="userModelKey">The instance to copy, or null for an empty instance.</param>
        public UserModelKey(UserModelKey? userModelKey)
            : base(userModelKey)
        {
            if (userModelKey is not null)
            {
                encrypted = userModelKey.encrypted;
                nonce = userModelKey.nonce;
                version = userModelKey.version;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserModelKey"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public UserModelKey(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the AES-256-GCM ciphertext followed by its 16-byte tag, as Base64.
        /// </summary>
        [JsonIgnore]
        public string? Encrypted => encrypted;

        /// <summary>
        /// Gets the 12-byte nonce of the encryption, as Base64.
        /// </summary>
        [JsonIgnore]
        public string? Nonce => nonce;

        /// <summary>
        /// Gets the number of the web server's secret the key was encrypted with.
        /// </summary>
        [JsonIgnore]
        public int Version => version;
    }
}
