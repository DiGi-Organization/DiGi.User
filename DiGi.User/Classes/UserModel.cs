using DiGi.User.Enums;
using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.User.Classes
{
    /// <summary>
    /// Describes one AI model a user connected for the DiGi assistants: a cloud service with the user's own key, or a model on the user's own computer.
    /// <para>The key is never part of this object, only its last characters (<see cref="KeyHint"/>); the encrypted key is a separate <see cref="UserModelKey"/>.</para>
    /// </summary>
    public class UserModel : Core.Classes.SerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(CreatedAt))]
        private readonly DateTimeOffset createdAt;

        [JsonInclude, JsonPropertyName(nameof(Id))]
        private readonly Guid id;

        [JsonInclude, JsonPropertyName(nameof(IsDefault))]
        private readonly bool isDefault;

        [JsonInclude, JsonPropertyName(nameof(KeyHint))]
        private readonly string? keyHint;

        [JsonInclude, JsonPropertyName(nameof(Kind))]
        private readonly UserModelKind kind;

        [JsonInclude, JsonPropertyName(nameof(LastUsedAt))]
        private readonly DateTimeOffset? lastUsedAt;

        [JsonInclude, JsonPropertyName(nameof(Model))]
        private readonly string? model;

        [JsonInclude, JsonPropertyName(nameof(Name))]
        private readonly string? name;

        [JsonInclude, JsonPropertyName(nameof(NodeId))]
        private readonly Guid? nodeId;

        [JsonInclude, JsonPropertyName(nameof(Provider))]
        private readonly string? provider;

        [JsonInclude, JsonPropertyName(nameof(TestedAt))]
        private readonly DateTimeOffset? testedAt;

        [JsonInclude, JsonPropertyName(nameof(TestResult))]
        private readonly UserModelTestResult testResult;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserModel"/> class.
        /// </summary>
        /// <param name="id">The identifier of the connection. The web server chooses it, because the encrypted key is bound to it.</param>
        /// <param name="kind">Where the model runs.</param>
        /// <param name="name">The name the user gave the connection, unique within the account.</param>
        /// <param name="provider">The name of the cloud service, or null for a model on the user's own computer.</param>
        /// <param name="model">The model, as the service or the local program names it.</param>
        /// <param name="keyHint">The last characters of the key, or null when there is none.</param>
        /// <param name="nodeId">The machine the model runs on, or null for a cloud service.</param>
        /// <param name="isDefault">Whether new chats start with this model.</param>
        /// <param name="createdAt">When the connection was added.</param>
        /// <param name="lastUsedAt">When the connection was last used, or null.</param>
        /// <param name="testedAt">When the connection was last tested, or null.</param>
        /// <param name="testResult">The outcome of the last test.</param>
        public UserModel(
            Guid id,
            UserModelKind kind,
            string? name,
            string? provider,
            string? model,
            string? keyHint,
            Guid? nodeId,
            bool isDefault,
            DateTimeOffset createdAt,
            DateTimeOffset? lastUsedAt,
            DateTimeOffset? testedAt,
            UserModelTestResult testResult)
            : base()
        {
            this.id = id;
            this.kind = kind;
            this.name = name;
            this.provider = provider;
            this.model = model;
            this.keyHint = keyHint;
            this.nodeId = nodeId;
            this.isDefault = isDefault;
            this.createdAt = createdAt;
            this.lastUsedAt = lastUsedAt;
            this.testedAt = testedAt;
            this.testResult = testResult;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserModel"/> class as a copy of another instance.
        /// </summary>
        /// <param name="userModel">The instance to copy, or null for an empty instance.</param>
        public UserModel(UserModel? userModel)
            : base(userModel)
        {
            if (userModel is not null)
            {
                id = userModel.id;
                kind = userModel.kind;
                name = userModel.name;
                provider = userModel.provider;
                model = userModel.model;
                keyHint = userModel.keyHint;
                nodeId = userModel.nodeId;
                isDefault = userModel.isDefault;
                createdAt = userModel.createdAt;
                lastUsedAt = userModel.lastUsedAt;
                testedAt = userModel.testedAt;
                testResult = userModel.testResult;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserModel"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public UserModel(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets when the connection was added.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset CreatedAt => createdAt;

        /// <summary>
        /// Gets the identifier of the connection.
        /// </summary>
        [JsonIgnore]
        public Guid Id => id;

        /// <summary>
        /// Gets a value indicating whether new chats start with this model.
        /// </summary>
        [JsonIgnore]
        public bool IsDefault => isDefault;

        /// <summary>
        /// Gets the last characters of the key, or null when there is none.
        /// </summary>
        [JsonIgnore]
        public string? KeyHint => keyHint;

        /// <summary>
        /// Gets where the model runs.
        /// </summary>
        [JsonIgnore]
        public UserModelKind Kind => kind;

        /// <summary>
        /// Gets when the connection was last used, or null.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? LastUsedAt => lastUsedAt;

        /// <summary>
        /// Gets the model, as the service or the local program names it.
        /// </summary>
        [JsonIgnore]
        public string? Model => model;

        /// <summary>
        /// Gets the name the user gave the connection.
        /// </summary>
        [JsonIgnore]
        public string? Name => name;

        /// <summary>
        /// Gets the machine the model runs on, or null for a cloud service.
        /// </summary>
        [JsonIgnore]
        public Guid? NodeId => nodeId;

        /// <summary>
        /// Gets the name of the cloud service, or null for a model on the user's own computer.
        /// </summary>
        [JsonIgnore]
        public string? Provider => provider;

        /// <summary>
        /// Gets when the connection was last tested, or null.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? TestedAt => testedAt;

        /// <summary>
        /// Gets the outcome of the last test.
        /// </summary>
        [JsonIgnore]
        public UserModelTestResult TestResult => testResult;
    }
}
