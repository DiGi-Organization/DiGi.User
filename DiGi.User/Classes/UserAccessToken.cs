using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.User.Classes
{
    /// <summary>
    /// Describes one personal access token of a user: a long-lived, revocable, scope-limited credential a script or an AI model presents instead of the user's one-hour session token.
    /// <para>The secret itself is never part of this object: it is shown once when the token is created and only its SHA-256 hash is stored, beside this description, in the <c>user_access_tokens</c> table.</para>
    /// </summary>
    public class UserAccessToken : Core.Classes.SerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(CreatedAt))]
        private readonly DateTimeOffset createdAt;

        [JsonInclude, JsonPropertyName(nameof(ExpiresAt))]
        private readonly DateTimeOffset expiresAt;

        [JsonInclude, JsonPropertyName(nameof(Id))]
        private readonly Guid id;

        [JsonInclude, JsonPropertyName(nameof(Name))]
        private readonly string? name;

        [JsonInclude, JsonPropertyName(nameof(RevokedAt))]
        private readonly DateTimeOffset? revokedAt;

        [JsonInclude, JsonPropertyName(nameof(Scope))]
        private readonly string? scope;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserAccessToken"/> class.
        /// </summary>
        /// <param name="id">The identifier of the token, by which its owner lists and revokes it.</param>
        /// <param name="name">The label the owner gave the token, such as the name of the tool that uses it.</param>
        /// <param name="scope">The scope the token is limited to; a route accepts the token only for the scope it names.</param>
        /// <param name="createdAt">When the token was created.</param>
        /// <param name="expiresAt">When the token stops being accepted.</param>
        /// <param name="revokedAt">When the owner revoked the token, or null while it is not revoked.</param>
        public UserAccessToken(Guid id, string? name, string? scope, DateTimeOffset createdAt, DateTimeOffset expiresAt, DateTimeOffset? revokedAt)
            : base()
        {
            this.id = id;
            this.name = name;
            this.scope = scope;
            this.createdAt = createdAt;
            this.expiresAt = expiresAt;
            this.revokedAt = revokedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserAccessToken"/> class as a copy of another instance.
        /// </summary>
        /// <param name="userAccessToken">The token description to copy, or null for an empty instance.</param>
        public UserAccessToken(UserAccessToken? userAccessToken)
            : base(userAccessToken)
        {
            if (userAccessToken is not null)
            {
                id = userAccessToken.id;
                name = userAccessToken.name;
                scope = userAccessToken.scope;
                createdAt = userAccessToken.createdAt;
                expiresAt = userAccessToken.expiresAt;
                revokedAt = userAccessToken.revokedAt;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserAccessToken"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public UserAccessToken(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets when the token was created.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset CreatedAt => createdAt;

        /// <summary>
        /// Gets when the token stops being accepted.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset ExpiresAt => expiresAt;

        /// <summary>
        /// Gets the identifier of the token, by which its owner lists and revokes it.
        /// </summary>
        [JsonIgnore]
        public Guid Id => id;

        /// <summary>
        /// Gets the label the owner gave the token.
        /// </summary>
        [JsonIgnore]
        public string? Name => name;

        /// <summary>
        /// Gets when the owner revoked the token, or null while it is not revoked.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? RevokedAt => revokedAt;

        /// <summary>
        /// Gets the scope the token is limited to.
        /// </summary>
        [JsonIgnore]
        public string? Scope => scope;
    }
}
